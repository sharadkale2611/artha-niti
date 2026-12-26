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

        // GET CURRENT TENANT ID
        private int GetTenantId()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var tenantClaim = user?.FindFirst("TenantId")?.Value;

            if (user?.Identity?.IsAuthenticated != true)
            {
                throw new UnauthorizedAccessException(
                    "User is not authenticated.");
            }

            if (!int.TryParse(tenantClaim, out int tenantId) ||
                tenantId <= 0)
            {
                throw new UnauthorizedAccessException(
                    "A valid TenantId claim is required.");
            }

            return tenantId;
        }

        // GET CURRENT USER ID
        private string? GetCurrentUserId()
        {
            var user = _httpContextAccessor.HttpContext?.User;

            return user?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? user?.FindFirst("sub")?.Value;
        }

        // GET WEB ROOT PATH
        private string GetWebRootPath()
        {
            var webRoot = _environment.WebRootPath;

            if (string.IsNullOrWhiteSpace(webRoot))
            {
                webRoot = Path.Combine(
                    _environment.ContentRootPath,
                    "wwwroot");
            }

            Directory.CreateDirectory(webRoot);

            return Path.GetFullPath(webRoot);
        }

        // GET ALL GST CHALLANS
        public async Task<List<GSTChallanResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            try
            {
                int tenantId = GetTenantId();

                var entities = await _context.GSTChallans
                    .AsNoTracking()
                    .Where(x =>
                        x.TenantId == tenantId &&
                        !x.IsDeleted)
                    .OrderByDescending(x => x.GSTChallanId)
                    .ToListAsync(cancellationToken);

                return entities.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving GST Challans.");
                throw;
            }
        }

        // GET GST CHALLAN BY ID
        public async Task<GSTChallanResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (id <= 0)
                    throw new InvalidOperationException(
                        "Invalid GST Challan ID.");

                int tenantId = GetTenantId();

                var entity = await _context.GSTChallans
                    .AsNoTracking()
                    .FirstOrDefaultAsync(
                        x => x.GSTChallanId == id &&
                             x.TenantId == tenantId &&
                             !x.IsDeleted,
                        cancellationToken);

                return entity == null ? null : MapToResponse(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error retrieving GST Challan. ID: {Id}",
                    id);

                throw;
            }
        }

        // VALIDATE CLIENT, GST REGISTRATION AND GST RETURN
        private async Task ValidateRelationshipsAsync(
            int tenantId,
            long clientId,
            int registrationId,
            int? returnId,
            CancellationToken cancellationToken)
        {
            // CLIENT TABLE PRIMARY KEY IS Id (long)
            bool clientExists = await _context.Clients
                .AnyAsync(
                    x => x.Id == clientId &&
                         x.TenantId == tenantId &&
                         !x.IsDeleted,
                    cancellationToken);

            if (!clientExists)
            {
                throw new InvalidOperationException(
                    "Selected Client does not exist for this Tenant.");
            }

            // GST REGISTRATION VALIDATION
            bool registrationExists =
                await _context.ClientGSTRegistrations
                    .AnyAsync(
                        x => x.GSTRegistrationId == registrationId &&
                             x.ClientId == clientId &&
                             x.TenantId == tenantId &&
                             !x.IsDeleted,
                        cancellationToken);

            if (!registrationExists)
            {
                throw new InvalidOperationException(
                    "Selected GST Registration does not belong to this Client.");
            }

            // GST RETURN VALIDATION
            if (returnId.HasValue)
            {
                bool returnExists = await _context.GSTReturns
                    .AnyAsync(
                        x => x.GSTReturnId == returnId.Value &&
                             x.ClientId == clientId &&
                             x.GSTRegistrationId == registrationId &&
                             x.TenantId == tenantId &&
                             !x.IsDeleted,
                        cancellationToken);

                if (!returnExists)
                {
                    throw new InvalidOperationException(
                        "Selected GST Return does not match the Client and GST Registration.");
                }
            }
        }

        // CREATE GST CHALLAN
        public async Task<GSTChallanResponseDto> CreateAsync(
            GSTChallanCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            string? newReceiptPath = null;

            try
            {
                if (dto == null)
                {
                    throw new InvalidOperationException(
                        "GST Challan details are required.");
                }

                int tenantId = GetTenantId();
                string? userId = GetCurrentUserId();

                _logger.LogInformation(
                    "Creating GST Challan. TenantId: {TenantId}, ClientId: {ClientId}, RegistrationId: {RegistrationId}, ReturnId: {ReturnId}",
                    tenantId,
                    dto.Id,
                    dto.GSTRegistrationId,
                    dto.GSTReturnId);

                ValidateRequiredDetails(
                    dto.Id,
                    dto.GSTRegistrationId,
                    dto.ChallanDate);

                ValidateAmounts(
                    dto.IGSTAmount,
                    dto.CGSTAmount,
                    dto.SGSTAmount,
                    dto.CESSAmount,
                    dto.InterestAmount,
                    dto.LateFeeAmount);

                await ValidateRelationshipsAsync(
                    tenantId,
                    dto.Id,
                    dto.GSTRegistrationId,
                    dto.GSTReturnId,
                    cancellationToken);

                var entity = new GSTChallan
                {
                    TenantId = tenantId,

                    Id = dto.Id,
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
                        : dto.PaymentStatus.Trim(),

                    IsActive = dto.IsActive,
                    IsDeleted = false,

                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId
                };

                // OPTIONAL RECEIPT FILE
                if (dto.ReceiptFile != null &&
                    dto.ReceiptFile.Length > 0)
                {
                    newReceiptPath = await SaveReceiptAsync(
                        dto.ReceiptFile,
                        cancellationToken);

                    entity.ReceiptPath = newReceiptPath;
                }

                _context.GSTChallans.Add(entity);

                await _context.SaveChangesAsync(cancellationToken);

                _logger.LogInformation(
                    "GST Challan created successfully. GSTChallanId: {Id}",
                    entity.GSTChallanId);

                return MapToResponse(entity);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex,
                    "Database error while creating GST Challan. Inner error: {InnerMessage}",
                    ex.InnerException?.Message);

                if (!string.IsNullOrWhiteSpace(newReceiptPath))
                    DeleteReceiptFileSafely(newReceiptPath);

                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "GST Challan creation failed.");

                if (!string.IsNullOrWhiteSpace(newReceiptPath))
                    DeleteReceiptFileSafely(newReceiptPath);

                throw;
            }
        }

        // UPDATE GST CHALLAN
        public async Task<GSTChallanResponseDto?> UpdateAsync(
            int id,
            GSTChallanUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            string? newReceiptPath = null;
            string? oldReceiptPath = null;

            try
            {
                if (id <= 0)
                    throw new InvalidOperationException(
                        "Invalid GST Challan ID.");

                if (dto == null)
                    throw new InvalidOperationException(
                        "GST Challan details are required.");

                int tenantId = GetTenantId();
                string? userId = GetCurrentUserId();

                var entity = await _context.GSTChallans
                    .FirstOrDefaultAsync(
                        x => x.GSTChallanId == id &&
                             x.TenantId == tenantId &&
                             !x.IsDeleted,
                        cancellationToken);

                if (entity == null)
                    return null;

                ValidateRequiredDetails(
                    dto.Id,
                    dto.GSTRegistrationId,
                    dto.ChallanDate);

                ValidateAmounts(
                    dto.IGSTAmount,
                    dto.CGSTAmount,
                    dto.SGSTAmount,
                    dto.CESSAmount,
                    dto.InterestAmount,
                    dto.LateFeeAmount);

                await ValidateRelationshipsAsync(
                    tenantId,
                    dto.Id,
                    dto.GSTRegistrationId,
                    dto.GSTReturnId,
                    cancellationToken);

                oldReceiptPath = entity.ReceiptPath;

                // UPLOAD NEW RECEIPT IF PROVIDED
                if (dto.ReceiptFile != null &&
                    dto.ReceiptFile.Length > 0)
                {
                    newReceiptPath = await SaveReceiptAsync(
                        dto.ReceiptFile,
                        cancellationToken);
                }

                entity.Id = dto.Id;
                entity.GSTRegistrationId = dto.GSTRegistrationId;
                entity.GSTReturnId = dto.GSTReturnId;

                entity.ChallanNumber = dto.ChallanNumber;
                entity.CPIN = dto.CPIN;
                entity.CIN = dto.CIN;

                entity.ChallanDate = dto.ChallanDate;
                entity.ReturnPeriod = dto.ReturnPeriod;

                entity.IGSTAmount = dto.IGSTAmount;
                entity.CGSTAmount = dto.CGSTAmount;
                entity.SGSTAmount = dto.SGSTAmount;
                entity.CESSAmount = dto.CESSAmount;
                entity.InterestAmount = dto.InterestAmount;
                entity.LateFeeAmount = dto.LateFeeAmount;

                entity.TotalAmount = CalculateTotal(
                    dto.IGSTAmount,
                    dto.CGSTAmount,
                    dto.SGSTAmount,
                    dto.CESSAmount,
                    dto.InterestAmount,
                    dto.LateFeeAmount);

                entity.PaymentMode = dto.PaymentMode;
                entity.PaymentReference = dto.PaymentReference;
                entity.PaymentDate = dto.PaymentDate;

                entity.PaymentStatus = string.IsNullOrWhiteSpace(
                    dto.PaymentStatus)
                    ? "Pending"
                    : dto.PaymentStatus.Trim();

                entity.IsActive = dto.IsActive;

                if (newReceiptPath != null)
                    entity.ReceiptPath = newReceiptPath;

                entity.UpdatedAt = DateTime.UtcNow;
                entity.UpdatedBy = userId;

                await _context.SaveChangesAsync(cancellationToken);

                if (newReceiptPath != null)
                    DeleteReceiptFileSafely(oldReceiptPath);

                _logger.LogInformation(
                    "GST Challan updated successfully. ID: {Id}",
                    id);

                return MapToResponse(entity);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex,
                    "Database error while updating GST Challan. ID: {Id}. Inner error: {InnerMessage}",
                    id,
                    ex.InnerException?.Message);

                if (!string.IsNullOrWhiteSpace(newReceiptPath))
                    DeleteReceiptFileSafely(newReceiptPath);

                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "GST Challan update failed. ID: {Id}",
                    id);

                if (!string.IsNullOrWhiteSpace(newReceiptPath))
                    DeleteReceiptFileSafely(newReceiptPath);

                throw;
            }
        }

        // SOFT DELETE GST CHALLAN
        public async Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (id <= 0)
                    throw new InvalidOperationException(
                        "Invalid GST Challan ID.");

                int tenantId = GetTenantId();

                var entity = await _context.GSTChallans
                    .FirstOrDefaultAsync(
                        x => x.GSTChallanId == id &&
                             x.TenantId == tenantId &&
                             !x.IsDeleted,
                        cancellationToken);

                if (entity == null)
                    return false;

                entity.IsDeleted = true;
                entity.IsActive = false;
                entity.UpdatedAt = DateTime.UtcNow;
                entity.UpdatedBy = GetCurrentUserId();

                await _context.SaveChangesAsync(cancellationToken);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error deleting GST Challan. ID: {Id}",
                    id);

                throw;
            }
        }

        // SAVE RECEIPT FILE
        private async Task<string> SaveReceiptAsync(
            IFormFile file,
            CancellationToken cancellationToken)
        {
            if (file == null || file.Length <= 0)
                throw new InvalidOperationException(
                    "Please select a receipt file.");

            if (file.Length > MaxFileSize)
                throw new InvalidOperationException(
                    "Receipt file size cannot exceed 10 MB.");

            string extension = Path.GetExtension(file.FileName)
                .ToLowerInvariant();

            if (!AllowedExtensions.Contains(extension))
                throw new InvalidOperationException(
                    "Only PDF, JPG, JPEG and PNG files are allowed.");

            string webRoot = GetWebRootPath();

            string folderPath = Path.GetFullPath(
                Path.Combine(webRoot, "uploads", "gst-challans"));

            Directory.CreateDirectory(folderPath);

            string fileName = $"{Guid.NewGuid():N}{extension}";

            string fullPath = Path.GetFullPath(
                Path.Combine(folderPath, fileName));

            string allowedPrefix =
                folderPath + Path.DirectorySeparatorChar;

            if (!fullPath.StartsWith(
                allowedPrefix,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Invalid receipt file path.");
            }

            await using (var stream = new FileStream(
                fullPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                81920,
                FileOptions.Asynchronous))
            {
                await file.CopyToAsync(stream, cancellationToken);
            }

            _logger.LogInformation(
                "GST Challan receipt uploaded: {FileName}",
                fileName);

            return $"uploads/gst-challans/{fileName}";
        }

        // DELETE RECEIPT FILE SAFELY
        private void DeleteReceiptFileSafely(string? receiptPath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(receiptPath))
                    return;

                string webRoot = GetWebRootPath();

                string folderPath = Path.GetFullPath(
                    Path.Combine(webRoot, "uploads", "gst-challans"));

                string normalizedPath = receiptPath.Replace(
                    '/',
                    Path.DirectorySeparatorChar);

                string fullPath = Path.GetFullPath(
                    Path.Combine(webRoot, normalizedPath));

                string allowedPrefix =
                    folderPath + Path.DirectorySeparatorChar;

                if (!fullPath.StartsWith(
                    allowedPrefix,
                    StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogWarning(
                        "Receipt deletion skipped due to invalid path: {Path}",
                        receiptPath);

                    return;
                }

                if (File.Exists(fullPath))
                    File.Delete(fullPath);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Could not delete GST Challan receipt: {Path}",
                    receiptPath);
            }
        }

        // CALCULATE TOTAL AMOUNT
        private static decimal CalculateTotal(
            decimal igst,
            decimal cgst,
            decimal sgst,
            decimal cess,
            decimal interest,
            decimal lateFee)
        {
            return igst + cgst + sgst + cess + interest + lateFee;
        }

        // VALIDATE AMOUNTS
        private static void ValidateAmounts(params decimal[] amounts)
        {
            if (amounts.Any(x => x < 0))
                throw new InvalidOperationException(
                    "GST Challan amounts cannot be negative.");
        }

        // VALIDATE REQUIRED DETAILS
        private static void ValidateRequiredDetails(
            long clientId,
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

        // MAP ENTITY TO RESPONSE DTO
        private static GSTChallanResponseDto MapToResponse(
            GSTChallan entity)
        {
            return new GSTChallanResponseDto
            {
                GSTChallanId = entity.GSTChallanId,
                TenantId = entity.TenantId,

                Id = entity.Id,
                GSTRegistrationId = entity.GSTRegistrationId,
                GSTReturnId = entity.GSTReturnId,

                ChallanNumber = entity.ChallanNumber,
                CPIN = entity.CPIN,
                CIN = entity.CIN,

                ChallanDate = entity.ChallanDate,
                ReturnPeriod = entity.ReturnPeriod,

                IGSTAmount = entity.IGSTAmount,
                CGSTAmount = entity.CGSTAmount,
                SGSTAmount = entity.SGSTAmount,
                CESSAmount = entity.CESSAmount,
                InterestAmount = entity.InterestAmount,
                LateFeeAmount = entity.LateFeeAmount,
                TotalAmount = entity.TotalAmount,

                PaymentMode = entity.PaymentMode,
                PaymentReference = entity.PaymentReference,
                PaymentDate = entity.PaymentDate,
                PaymentStatus = entity.PaymentStatus,

                ReceiptPath = entity.ReceiptPath,

                IsActive = entity.IsActive,
                CreatedAt = entity.CreatedAt,
                CreatedBy = entity.CreatedBy,
                UpdatedAt = entity.UpdatedAt,
                UpdatedBy = entity.UpdatedBy
            };
        }
    }
}
