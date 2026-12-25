
using ArthaNiti.Application.DTOs.GSTChallan;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace ArthaNiti.Infrastructure.Services
{
    public class GSTChallanService : IGSTChallanService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<GSTChallanService> _logger;

        private const long MaxFileSize = 10 * 1024 * 1024;

        private static readonly string[] AllowedExtensions =
        {
            ".pdf", ".jpg", ".jpeg", ".png"
        };

        public GSTChallanService(
            ArthaNitiDbContext context,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment environment,
            ILogger<GSTChallanService> logger)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _environment = environment;
            _logger = logger;
        }

        // Current Tenant ID
        private int GetTenantId()
        {
            var tenantIdValue = _httpContextAccessor.HttpContext?
                .User?.FindFirst("TenantId")?.Value;

            if (!int.TryParse(tenantIdValue, out int tenantId) ||
                tenantId <= 0)
            {
                throw new UnauthorizedAccessException(
                    "A valid TenantId claim is required.");
            }

            return tenantId;
        }

        // Current User ID
        private string? GetCurrentUserId()
        {
            return _httpContextAccessor.HttpContext?
                .User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? _httpContextAccessor.HttpContext?
                .User?.FindFirst("sub")?.Value;
        }

        // Get All GST Challans
        public async Task<List<GSTChallanResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            int tenantId = GetTenantId();

            var challans = await _context.GSTChallans
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    !x.IsDeleted)
                .OrderByDescending(x => x.GSTChallanId)
                .ToListAsync(cancellationToken);

            return challans
                .Select(MapToResponse)
                .ToList();
        }

        // Get GST Challan By ID
        public async Task<GSTChallanResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            int tenantId = GetTenantId();

            var challan = await _context.GSTChallans
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.GSTChallanId == id &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted,
                    cancellationToken);

            return challan == null
                ? null
                : MapToResponse(challan);
        }

        // Create GST Challan
        public async Task<GSTChallanResponseDto> CreateAsync(
            GSTChallanCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            var stopwatch = Stopwatch.StartNew();
            string? newReceiptPath = null;

            try
            {
                _logger.LogInformation(
                    "GST Challan Create Started.");

                if (dto == null)
                    throw new InvalidOperationException(
                        "GST Challan data is required.");

                int tenantId = GetTenantId();
                string? userId = GetCurrentUserId();

                _logger.LogInformation(
                    "GST Challan TenantId: {TenantId}, ClientId: {ClientId}, GSTRegistrationId: {GSTRegistrationId}",
                    tenantId,
                    dto.ClientId,
                    dto.GSTRegistrationId);

                ValidateAmounts(
                    dto.IGSTAmount,
                    dto.CGSTAmount,
                    dto.SGSTAmount,
                    dto.CESSAmount,
                    dto.InterestAmount,
                    dto.LateFeeAmount);

                ValidateRequiredDetails(
                    dto.ClientId,
                    dto.GSTRegistrationId,
                    dto.ChallanDate);

                cancellationToken.ThrowIfCancellationRequested();

                var challan = new GSTChallan
                {
                    TenantId = tenantId,
                    ClientId = dto.ClientId,
                    GSTRegistrationId = dto.GSTRegistrationId,
                    GSTReturnId = dto.GSTReturnId,

                    ChallanNumber = dto.ChallanNumber,
                    CPIN = dto.CPIN,
                    CIN = dto.CIN,
                    ChallanDate = dto.ChallanDate,
                    ReturnPeriod = dto.ReturnPeriod,

                    IGSTAmount = dto.IGSTAmount,
                    CGSTAmount = dto.CGSTAmount,
                    SGSTAmount = dto.SGSTAmount,
                    CESSAmount = dto.CESSAmount,
                    InterestAmount = dto.InterestAmount,
                    LateFeeAmount = dto.LateFeeAmount,

                    TotalAmount = CalculateTotal(
                        dto.IGSTAmount,
                        dto.CGSTAmount,
                        dto.SGSTAmount,
                        dto.CESSAmount,
                        dto.InterestAmount,
                        dto.LateFeeAmount),

                    PaymentMode = dto.PaymentMode,
                    PaymentReference = dto.PaymentReference,
                    PaymentDate = dto.PaymentDate,

                    PaymentStatus = string.IsNullOrWhiteSpace(
                        dto.PaymentStatus)
                        ? "Pending"
                        : dto.PaymentStatus,

                    IsActive = dto.IsActive,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId
                };

                // Receipt upload
                if (dto.ReceiptFile != null)
                {
                    _logger.LogInformation(
                        "GST Challan receipt upload started.");

                    newReceiptPath = await SaveReceiptAsync(
                        dto.ReceiptFile,
                        cancellationToken);

                    challan.ReceiptPath = newReceiptPath;

                    _logger.LogInformation(
                        "GST Challan receipt upload completed.");
                }

                cancellationToken.ThrowIfCancellationRequested();

                _logger.LogInformation(
                    "Adding GST Challan entity to DbContext.");

                _context.GSTChallans.Add(challan);

                _logger.LogInformation(
                    "GST Challan SaveChangesAsync started.");

                await _context.SaveChangesAsync(cancellationToken);

                _logger.LogInformation(
                    "GST Challan saved successfully. ID: {GSTChallanId}. Time: {Elapsed} ms",
                    challan.GSTChallanId,
                    stopwatch.ElapsedMilliseconds);

                return MapToResponse(challan);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "GST Challan Create failed after {Elapsed} ms.",
                    stopwatch.ElapsedMilliseconds);

                if (!string.IsNullOrWhiteSpace(newReceiptPath))
                    DeleteReceiptFileSafely(newReceiptPath);

                throw;
            }
        }

        // Update GST Challan
        public async Task<GSTChallanResponseDto?> UpdateAsync(
            int id,
            GSTChallanUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            var stopwatch = Stopwatch.StartNew();

            string? oldReceiptPath = null;
            string? newReceiptPath = null;

            try
            {
                _logger.LogInformation(
                    "GST Challan Update Started. ID: {Id}",
                    id);

                if (dto == null)
                    throw new InvalidOperationException(
                        "GST Challan data is required.");

                int tenantId = GetTenantId();
                string? userId = GetCurrentUserId();

                var challan = await _context.GSTChallans
                    .FirstOrDefaultAsync(x =>
                        x.GSTChallanId == id &&
                        x.TenantId == tenantId &&
                        !x.IsDeleted,
                        cancellationToken);

                if (challan == null)
                {
                    _logger.LogWarning(
                        "GST Challan not found. ID: {Id}",
                        id);

                    return null;
                }

                ValidateAmounts(
                    dto.IGSTAmount,
                    dto.CGSTAmount,
                    dto.SGSTAmount,
                    dto.CESSAmount,
                    dto.InterestAmount,
                    dto.LateFeeAmount);

                ValidateRequiredDetails(
                    dto.ClientId,
                    dto.GSTRegistrationId,
                    dto.ChallanDate);

                oldReceiptPath = challan.ReceiptPath;

                // Upload new receipt first
                if (dto.ReceiptFile != null)
                {
                    _logger.LogInformation(
                        "GST Challan update receipt upload started.");

                    newReceiptPath = await SaveReceiptAsync(
                        dto.ReceiptFile,
                        cancellationToken);
                }

                challan.ClientId = dto.ClientId;
                challan.GSTRegistrationId = dto.GSTRegistrationId;
                challan.GSTReturnId = dto.GSTReturnId;

                challan.ChallanNumber = dto.ChallanNumber;
                challan.CPIN = dto.CPIN;
                challan.CIN = dto.CIN;
                challan.ChallanDate = dto.ChallanDate;
                challan.ReturnPeriod = dto.ReturnPeriod;

                challan.IGSTAmount = dto.IGSTAmount;
                challan.CGSTAmount = dto.CGSTAmount;
                challan.SGSTAmount = dto.SGSTAmount;
                challan.CESSAmount = dto.CESSAmount;
                challan.InterestAmount = dto.InterestAmount;
                challan.LateFeeAmount = dto.LateFeeAmount;

                challan.TotalAmount = CalculateTotal(
                    dto.IGSTAmount,
                    dto.CGSTAmount,
                    dto.SGSTAmount,
                    dto.CESSAmount,
                    dto.InterestAmount,
                    dto.LateFeeAmount);

                challan.PaymentMode = dto.PaymentMode;
                challan.PaymentReference = dto.PaymentReference;
                challan.PaymentDate = dto.PaymentDate;
                challan.PaymentStatus = string.IsNullOrWhiteSpace(
                    dto.PaymentStatus)
                    ? "Pending"
                    : dto.PaymentStatus;

                challan.IsActive = dto.IsActive;

                if (newReceiptPath != null)
                    challan.ReceiptPath = newReceiptPath;

                challan.UpdatedAt = DateTime.UtcNow;
                challan.UpdatedBy = userId;

                _logger.LogInformation(
                    "GST Challan Update SaveChangesAsync started. ID: {Id}",
                    id);

                await _context.SaveChangesAsync(cancellationToken);

                _logger.LogInformation(
                    "GST Challan updated successfully. ID: {Id}. Time: {Elapsed} ms",
                    id,
                    stopwatch.ElapsedMilliseconds);

                // Delete old receipt only after DB save succeeds
                if (newReceiptPath != null)
                    DeleteReceiptFileSafely(oldReceiptPath);

                return MapToResponse(challan);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "GST Challan Update failed. ID: {Id}. Time: {Elapsed} ms",
                    id,
                    stopwatch.ElapsedMilliseconds);

                if (!string.IsNullOrWhiteSpace(newReceiptPath))
                    DeleteReceiptFileSafely(newReceiptPath);

                throw;
            }
        }

        // Soft Delete GST Challan
        public async Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            int tenantId = GetTenantId();

            var challan = await _context.GSTChallans
                .FirstOrDefaultAsync(x =>
                    x.GSTChallanId == id &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted,
                    cancellationToken);

            if (challan == null)
                return false;

            challan.IsDeleted = true;
            challan.IsActive = false;
            challan.UpdatedAt = DateTime.UtcNow;
            challan.UpdatedBy = GetCurrentUserId();

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }

        // Save Receipt in wwwroot/uploads/gst-challans
        private async Task<string> SaveReceiptAsync(
            IFormFile file,
            CancellationToken cancellationToken)
        {
            if (file.Length <= 0)
                throw new InvalidOperationException(
                    "Receipt file is empty.");

            if (file.Length > MaxFileSize)
                throw new InvalidOperationException(
                    "Receipt file size cannot exceed 10 MB.");

            string extension = Path.GetExtension(file.FileName)
                .ToLowerInvariant();

            if (!AllowedExtensions.Contains(extension))
                throw new InvalidOperationException(
                    "Only PDF, JPG, JPEG and PNG files are allowed.");

            string webRootPath = _environment.WebRootPath;

            if (string.IsNullOrWhiteSpace(webRootPath))
            {
                webRootPath = Path.Combine(
                    _environment.ContentRootPath,
                    "wwwroot");
            }

            string folderPath = Path.Combine(
                webRootPath,
                "uploads",
                "gst-challans");

            Directory.CreateDirectory(folderPath);

            string fileName = $"{Guid.NewGuid()}{extension}";
            string fullPath = Path.Combine(folderPath, fileName);

            await using (var stream = new FileStream(
                fullPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                81920,
                FileOptions.Asynchronous))
            {
                await file.CopyToAsync(
                    stream,
                    cancellationToken);
            }

            return $"uploads/gst-challans/{fileName}";
        }

        // Delete receipt safely
        private void DeleteReceiptFileSafely(string? receiptPath)
        {
            try
            {
                DeleteReceiptFile(receiptPath);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Could not delete GST Challan receipt file: {Path}",
                    receiptPath);
            }
        }

        // Delete receipt from wwwroot
        private void DeleteReceiptFile(string? receiptPath)
        {
            if (string.IsNullOrWhiteSpace(receiptPath))
                return;

            string webRootPath = _environment.WebRootPath;

            if (string.IsNullOrWhiteSpace(webRootPath))
            {
                webRootPath = Path.Combine(
                    _environment.ContentRootPath,
                    "wwwroot");
            }

            string relativePath = receiptPath.Replace(
                '/',
                Path.DirectorySeparatorChar);

            string fullPath = Path.GetFullPath(
                Path.Combine(webRootPath, relativePath));

            string allowedFolder = Path.GetFullPath(
                Path.Combine(
                    webRootPath,
                    "uploads",
                    "gst-challans"));

            string allowedPrefix =
                allowedFolder + Path.DirectorySeparatorChar;

            if (!fullPath.StartsWith(
                allowedPrefix,
                StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }

        // Calculate Total Amount
        private decimal CalculateTotal(
            decimal igst,
            decimal cgst,
            decimal sgst,
            decimal cess,
            decimal interest,
            decimal lateFee)
        {
            return igst + cgst + sgst + cess + interest + lateFee;
        }

        // Validate amounts
        private void ValidateAmounts(params decimal[] amounts)
        {
            if (amounts.Any(x => x < 0))
            {
                throw new InvalidOperationException(
                    "GST Challan amounts cannot be negative.");
            }
        }

        // Validate required details
        private void ValidateRequiredDetails(
            int clientId,
            int gstRegistrationId,
            DateTime challanDate)
        {
            if (clientId <= 0)
                throw new InvalidOperationException(
                    "Please select a valid Client.");

            if (gstRegistrationId <= 0)
                throw new InvalidOperationException(
                    "Please select a valid GST Registration.");

            if (challanDate == default)
                throw new InvalidOperationException(
                    "Challan Date is required.");
        }

        // Map Entity to Response DTO
        private GSTChallanResponseDto MapToResponse(
            GSTChallan challan)
        {
            return new GSTChallanResponseDto
            {
                GSTChallanId = challan.GSTChallanId,
                TenantId = challan.TenantId,

                ClientId = challan.ClientId,
                GSTRegistrationId = challan.GSTRegistrationId,
                GSTReturnId = challan.GSTReturnId,

                ChallanNumber = challan.ChallanNumber,
                CPIN = challan.CPIN,
                CIN = challan.CIN,

                ChallanDate = challan.ChallanDate,
                ReturnPeriod = challan.ReturnPeriod,

                IGSTAmount = challan.IGSTAmount,
                CGSTAmount = challan.CGSTAmount,
                SGSTAmount = challan.SGSTAmount,
                CESSAmount = challan.CESSAmount,
                InterestAmount = challan.InterestAmount,
                LateFeeAmount = challan.LateFeeAmount,
                TotalAmount = challan.TotalAmount,

                PaymentMode = challan.PaymentMode,
                PaymentReference = challan.PaymentReference,
                PaymentDate = challan.PaymentDate,
                PaymentStatus = challan.PaymentStatus,

                ReceiptPath = challan.ReceiptPath,

                IsActive = challan.IsActive,
                CreatedAt = challan.CreatedAt,
                UpdatedAt = challan.UpdatedAt
            };
        }
    }
}
