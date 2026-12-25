using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace ArthaNiti.Infrastructure.Services
{
    public class GSTReturnService : IGSTReturnService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly ILogger<GSTReturnService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GSTReturnService(
            ArthaNitiDbContext context,
            ILogger<GSTReturnService> logger,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        // GET ALL
        public async Task<List<GSTReturnResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            int tenantId = GetCurrentTenantId();

            return await _context.GSTReturns
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    !x.IsDeleted)
                .OrderByDescending(x => x.GSTReturnId)
                .Select(x => new GSTReturnResponseDto
                {
                    GSTReturnId = x.GSTReturnId,
                    TenantId = x.TenantId,
                    ClientId = x.ClientId,
                    GSTRegistrationId = x.GSTRegistrationId,
                    FinancialYearId = x.FinancialYearId,

                    ReturnType = x.ReturnType,
                    ReturnPeriod = x.ReturnPeriod,
                    DueDate = x.DueDate,

                    TotalInvoices = x.TotalInvoices,
                    TaxableValue = x.TaxableValue,

                    IGSTAmount = x.IGSTAmount,
                    CGSTAmount = x.CGSTAmount,
                    SGSTAmount = x.SGSTAmount,
                    CESSAmount = x.CESSAmount,

                    NetTaxLiability = x.NetTaxLiability,

                    ReturnStatus = x.ReturnStatus,
                    VersionNumber = x.VersionNumber,

                    PreparedBy = x.PreparedBy,
                    PreparedAt = x.PreparedAt,

                    SubmittedForReviewAt = x.SubmittedForReviewAt,

                    ApprovedBy = x.ApprovedBy,
                    ApprovedAt = x.ApprovedAt,

                    IsActive = x.IsActive,

                    CreatedAt = x.CreatedAt,
                    CreatedBy = x.CreatedBy,

                    UpdatedAt = x.UpdatedAt,
                    UpdatedBy = x.UpdatedBy
                })
                .ToListAsync(cancellationToken);
        }

        // GET BY ID
        public async Task<GSTReturnResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            int tenantId = GetCurrentTenantId();

            return await _context.GSTReturns
                .AsNoTracking()
                .Where(x =>
                    x.GSTReturnId == id &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted)
                .Select(x => new GSTReturnResponseDto
                {
                    GSTReturnId = x.GSTReturnId,
                    TenantId = x.TenantId,
                    ClientId = x.ClientId,
                    GSTRegistrationId = x.GSTRegistrationId,
                    FinancialYearId = x.FinancialYearId,

                    ReturnType = x.ReturnType,
                    ReturnPeriod = x.ReturnPeriod,
                    DueDate = x.DueDate,

                    TotalInvoices = x.TotalInvoices,
                    TaxableValue = x.TaxableValue,

                    IGSTAmount = x.IGSTAmount,
                    CGSTAmount = x.CGSTAmount,
                    SGSTAmount = x.SGSTAmount,
                    CESSAmount = x.CESSAmount,

                    NetTaxLiability = x.NetTaxLiability,

                    ReturnStatus = x.ReturnStatus,
                    VersionNumber = x.VersionNumber,

                    PreparedBy = x.PreparedBy,
                    PreparedAt = x.PreparedAt,

                    SubmittedForReviewAt = x.SubmittedForReviewAt,

                    ApprovedBy = x.ApprovedBy,
                    ApprovedAt = x.ApprovedAt,

                    IsActive = x.IsActive,

                    CreatedAt = x.CreatedAt,
                    CreatedBy = x.CreatedBy,

                    UpdatedAt = x.UpdatedAt,
                    UpdatedBy = x.UpdatedBy
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        // CREATE
        public async Task<GSTReturnResponseDto> CreateAsync(
            GSTReturnCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            decimal netTaxLiability = CalculateNetTaxLiability(
                dto.IGSTAmount,
                dto.CGSTAmount,
                dto.SGSTAmount,
                dto.CESSAmount);

            ValidateReturnDetails(
                dto.ReturnType,
                dto.ReturnPeriod,
                dto.TotalInvoices,
                dto.TaxableValue,
                dto.IGSTAmount,
                dto.CGSTAmount,
                dto.SGSTAmount,
                dto.CESSAmount,
                netTaxLiability);
            ValidateNetTaxLiability(dto.NetTaxLiability, netTaxLiability);

            int tenantId = GetCurrentTenantId();

            // Validate Client and GST Registration
            await ValidateRegistrationAsync(
                dto.ClientId,
                dto.GSTRegistrationId,
                tenantId,
                cancellationToken);

            var entity = new GSTReturn
            {
                TenantId = tenantId,

                ClientId = dto.ClientId,
                GSTRegistrationId = dto.GSTRegistrationId,
                FinancialYearId = dto.FinancialYearId,

                ReturnType = dto.ReturnType.Trim(),
                ReturnPeriod = dto.ReturnPeriod.Trim(),

                DueDate = dto.DueDate,

                TotalInvoices = dto.TotalInvoices,
                TaxableValue = dto.TaxableValue,

                IGSTAmount = dto.IGSTAmount,
                CGSTAmount = dto.CGSTAmount,
                SGSTAmount = dto.SGSTAmount,
                CESSAmount = dto.CESSAmount,

                NetTaxLiability = netTaxLiability,

                ReturnStatus = "Draft",
                VersionNumber = 1,

                PreparedBy = null,
                PreparedAt = null,

                SubmittedForReviewAt = null,

                ApprovedBy = null,
                ApprovedAt = null,

                IsActive = true,
                IsDeleted = false,

                CreatedAt = DateTime.Now,
                CreatedBy = GetCurrentUserId(),

                UpdatedAt = null,
                UpdatedBy = null
            };

            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        cancellationToken);

                _context.GSTReturns.Add(entity);

                await _context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                _logger.LogInformation(
                    "GST Return created successfully. GSTReturnId: {GSTReturnId}, TenantId: {TenantId}",
                    entity.GSTReturnId,
                    tenantId);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex,
                    "GST Return insert failed. TenantId: {TenantId}",
                    tenantId);

                throw new InvalidOperationException(
                    $"Failed to save GST Return: {ex.InnerException?.Message ?? ex.Message}",
                    ex);
            }

            var response = await GetByIdAsync(
                entity.GSTReturnId,
                cancellationToken);

            return response ?? throw new InvalidOperationException(
                "GST Return created but could not be retrieved.");
        }

        // UPDATE
        public async Task<GSTReturnResponseDto?> UpdateAsync(
            int id,
            GSTReturnUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            decimal netTaxLiability = CalculateNetTaxLiability(
                dto.IGSTAmount,
                dto.CGSTAmount,
                dto.SGSTAmount,
                dto.CESSAmount);

            ValidateReturnDetails(
                dto.ReturnType,
                dto.ReturnPeriod,
                dto.TotalInvoices,
                dto.TaxableValue,
                dto.IGSTAmount,
                dto.CGSTAmount,
                dto.SGSTAmount,
                dto.CESSAmount,
                netTaxLiability);
            ValidateNetTaxLiability(dto.NetTaxLiability, netTaxLiability);

            int tenantId = GetCurrentTenantId();

            var entity = await _context.GSTReturns
                .FirstOrDefaultAsync(
                    x =>
                        x.GSTReturnId == id &&
                        x.TenantId == tenantId &&
                        !x.IsDeleted,
                    cancellationToken);

            if (entity == null)
                return null;

            // Only Draft returns can be edited
            if (entity.ReturnStatus != "Draft")
            {
                throw new InvalidOperationException(
                    "Only Draft GST Returns can be updated.");
            }

            // Validate Client and GST Registration
            await ValidateRegistrationAsync(
                dto.ClientId,
                dto.GSTRegistrationId,
                tenantId,
                cancellationToken);

            entity.ClientId = dto.ClientId;
            entity.GSTRegistrationId = dto.GSTRegistrationId;
            entity.FinancialYearId = dto.FinancialYearId;

            entity.ReturnType = dto.ReturnType.Trim();
            entity.ReturnPeriod = dto.ReturnPeriod.Trim();

            entity.DueDate = dto.DueDate;

            entity.TotalInvoices = dto.TotalInvoices;
            entity.TaxableValue = dto.TaxableValue;

            entity.IGSTAmount = dto.IGSTAmount;
            entity.CGSTAmount = dto.CGSTAmount;
            entity.SGSTAmount = dto.SGSTAmount;
            entity.CESSAmount = dto.CESSAmount;

            entity.NetTaxLiability = netTaxLiability;

            entity.VersionNumber += 1;

            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = GetCurrentUserId();

            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        cancellationToken);

                await _context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                _logger.LogInformation(
                    "GST Return updated successfully. GSTReturnId: {GSTReturnId}, TenantId: {TenantId}",
                    id,
                    tenantId);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex,
                    "GST Return update failed. GSTReturnId: {GSTReturnId}",
                    id);

                throw new InvalidOperationException(
                    $"Failed to update GST Return: {ex.InnerException?.Message ?? ex.Message}",
                    ex);
            }

            return await GetByIdAsync(id, cancellationToken);
        }

        // SOFT DELETE
        public async Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            int tenantId = GetCurrentTenantId();

            var entity = await _context.GSTReturns
                .FirstOrDefaultAsync(
                    x =>
                        x.GSTReturnId == id &&
                        x.TenantId == tenantId &&
                        !x.IsDeleted,
                    cancellationToken);

            if (entity == null)
                return false;

            // Prevent deletion of approved/submitted returns
            if (entity.ReturnStatus != "Draft")
            {
                throw new InvalidOperationException(
                    "Only Draft GST Returns can be deleted.");
            }

            entity.IsDeleted = true;
            entity.IsActive = false;

            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = GetCurrentUserId();

            try
            {
                await _context.SaveChangesAsync(cancellationToken);

                _logger.LogInformation(
                    "GST Return deleted successfully. GSTReturnId: {GSTReturnId}, DeletedBy: {UserId}",
                    id,
                    entity.UpdatedBy);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex,
                    "GST Return deletion failed. GSTReturnId: {GSTReturnId}",
                    id);

                throw new InvalidOperationException(
                    $"Failed to delete GST Return: {ex.InnerException?.Message ?? ex.Message}",
                    ex);
            }

            return true;
        }

        // VALIDATE CLIENT AND GST REGISTRATION
        private async Task ValidateRegistrationAsync(
            int clientId,
            int registrationId,
            int tenantId,
            CancellationToken cancellationToken)
        {
            bool clientExists = await _context.Clients.AnyAsync(
                x =>
                    x.Id == clientId &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted,
                cancellationToken);

            if (!clientExists)
            {
                throw new InvalidOperationException(
                    "Client not found for this tenant.");
            }

            bool registrationExists =
                await _context.ClientGSTRegistrations.AnyAsync(
                    x =>
                        x.GSTRegistrationId == registrationId &&
                        x.ClientId == clientId &&
                        x.TenantId == tenantId &&
                        !x.IsDeleted,
                    cancellationToken);

            if (!registrationExists)
            {
                throw new InvalidOperationException(
                    "GST Registration not found for this client.");
            }
        }

        // VALIDATE GST RETURN DETAILS
        private static decimal CalculateNetTaxLiability(
            decimal igstAmount,
            decimal cgstAmount,
            decimal sgstAmount,
            decimal cessAmount)
        {
            return igstAmount + cgstAmount + sgstAmount + cessAmount;
        }

        private static void ValidateNetTaxLiability(
            decimal submittedAmount,
            decimal calculatedAmount)
        {
            if (submittedAmount != calculatedAmount)
            {
                throw new ArgumentException(
                    "Net Tax Liability must equal the sum of GST tax amounts.");
            }
        }

        private static void ValidateReturnDetails(
            string returnType,
            string returnPeriod,
            int totalInvoices,
            decimal taxableValue,
            decimal igstAmount,
            decimal cgstAmount,
            decimal sgstAmount,
            decimal cessAmount,
            decimal netTaxLiability)
        {
            if (string.IsNullOrWhiteSpace(returnType))
                throw new ArgumentException("Return Type is required.");

            if (string.IsNullOrWhiteSpace(returnPeriod))
                throw new ArgumentException("Return Period is required.");

            if (totalInvoices < 0)
                throw new ArgumentException(
                    "Total Invoices cannot be negative.");

            if (taxableValue < 0 ||
                igstAmount < 0 ||
                cgstAmount < 0 ||
                sgstAmount < 0 ||
                cessAmount < 0 ||
                netTaxLiability < 0)
            {
                throw new ArgumentException(
                    "GST amounts and taxable value cannot be negative.");
            }
        }

        // GET CURRENT TENANT ID
        private int GetCurrentTenantId()
        {
            var tenantIdClaim = _httpContextAccessor.HttpContext?
                .User?
                .FindFirst("TenantId")?.Value;

            if (string.IsNullOrWhiteSpace(tenantIdClaim) ||
                !int.TryParse(tenantIdClaim, out int tenantId))
            {
                throw new UnauthorizedAccessException(
                    "TenantId not found in logged-in user claims.");
            }

            return tenantId;
        }

        // GET CURRENT USER ID
        private string? GetCurrentUserId()
        {
            return _httpContextAccessor.HttpContext?
                .User?
                .FindFirst(ClaimTypes.NameIdentifier)?
                .Value;
        }
    }
}
