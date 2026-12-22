
using ArthaNiti.Application.DTOs.GSTReturns;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace ArthaNiti.Infrastructure.Services
{
    public class GSTReturnService : IGSTReturnService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<GSTReturnService> _logger;

        public GSTReturnService(
            ArthaNitiDbContext context,
            IHttpContextAccessor httpContextAccessor,
            ILogger<GSTReturnService> logger)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        private int GetTenantId()
        {
            var tenantId = _httpContextAccessor.HttpContext?
                .User.FindFirst("TenantId")?.Value
                ?? _httpContextAccessor.HttpContext?
                .User.FindFirst("tenantId")?.Value;

            if (!int.TryParse(tenantId, out var id) || id <= 0)
                throw new UnauthorizedAccessException("Invalid tenant.");

            return id;
        }

        private string GetUserId()
        {
            var userId = _httpContextAccessor.HttpContext?
                .User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? _httpContextAccessor.HttpContext?
                .User.FindFirst("sub")?.Value;

            if (string.IsNullOrWhiteSpace(userId))
                throw new UnauthorizedAccessException("Invalid user.");

            return userId;
        }

        private IQueryable<GSTReturn> GetQuery()
        {
            var tenantId = GetTenantId();

            return _context.GSTReturns
                .Where(x => x.TenantId == tenantId && !x.IsDeleted);
        }

        private static void ValidateReturnType(string? returnType)
        {
            if (string.IsNullOrWhiteSpace(returnType) ||
                !(returnType.Trim().Equals(
                    "GSTR-1", StringComparison.OrdinalIgnoreCase) ||
                  returnType.Trim().Equals(
                    "GSTR-3B", StringComparison.OrdinalIgnoreCase)))
            {
                throw new ArgumentException(
                    "Return type must be GSTR-1 or GSTR-3B.");
            }
        }

        private static void ValidateReturnStatus(int status)
        {
            if (status < 1 || status > 5)
                throw new ArgumentException("Invalid return status.");
        }

        private static void ValidateAmounts(
            int totalInvoices,
            decimal taxableValue,
            decimal igst,
            decimal cgst,
            decimal sgst,
            decimal cess,
            decimal netTaxLiability)
        {
            if (totalInvoices < 0 ||
                taxableValue < 0 ||
                igst < 0 ||
                cgst < 0 ||
                sgst < 0 ||
                cess < 0 ||
                netTaxLiability < 0)
            {
                throw new ArgumentException(
                    "Invoice count and tax amounts cannot be negative.");
            }
        }

        private static void ValidateReturn(GSTReturnCreateDto dto)
        {
            ValidateReturnType(dto.ReturnType);
            ValidateReturnStatus(dto.ReturnStatus);

            if (dto.ClientId <= 0 || dto.GSTRegistrationId <= 0)
                throw new ArgumentException(
                    "Valid Client and GST Registration are required.");

            if (string.IsNullOrWhiteSpace(dto.ReturnPeriod))
                throw new ArgumentException("Return period is required.");

            ValidateAmounts(
                dto.TotalInvoices,
                dto.TaxableValue,
                dto.IGSTAmount,
                dto.CGSTAmount,
                dto.SGSTAmount,
                dto.CESSAmount,
                dto.NetTaxLiability);
        }

        private static void ValidateReturn(GSTReturnUpdateDto dto)
        {
            ValidateReturnType(dto.ReturnType);
            ValidateReturnStatus(dto.ReturnStatus);

            if (dto.ClientId <= 0 || dto.GSTRegistrationId <= 0)
                throw new ArgumentException(
                    "Valid Client and GST Registration are required.");

            if (string.IsNullOrWhiteSpace(dto.ReturnPeriod))
                throw new ArgumentException("Return period is required.");

            ValidateAmounts(
                dto.TotalInvoices,
                dto.TaxableValue,
                dto.IGSTAmount,
                dto.CGSTAmount,
                dto.SGSTAmount,
                dto.CESSAmount,
                dto.NetTaxLiability);
        }

        // GET ALL GST RETURNS
        public async Task<IEnumerable<GSTReturnResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            try
            {
                var entities = await GetQuery()
                    .AsNoTracking()
                    .OrderByDescending(x => x.CreatedAt)
                    .ToListAsync(cancellationToken);

                return entities.Select(MapToResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving GST returns.");
                throw;
            }
        }

        // GET GST RETURN BY ID
        public async Task<GSTReturnResponseDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = await GetQuery()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(
                        x => x.GSTReturnId == id,
                        cancellationToken);

                return entity == null ? null : MapToResponse(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving GST return {Id}.", id);
                throw;
            }
        }

        // CREATE GST RETURN
        public async Task<GSTReturnResponseDto> CreateAsync(
            GSTReturnCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            try
            {
                ValidateReturn(dto);

                var entity = new GSTReturn
                {
                    TenantId = GetTenantId(),
                    ClientId = dto.ClientId,
                    GSTRegistrationId = dto.GSTRegistrationId,
                    FinancialYearId = dto.FinancialYearId,

                    ReturnType = dto.ReturnType.Trim().ToUpperInvariant(),
                    ReturnPeriod = dto.ReturnPeriod.Trim(),
                    DueDate = dto.DueDate?.Date,

                    TotalInvoices = dto.TotalInvoices,
                    TaxableValue = dto.TaxableValue,
                    IGSTAmount = dto.IGSTAmount,
                    CGSTAmount = dto.CGSTAmount,
                    SGSTAmount = dto.SGSTAmount,
                    CESSAmount = dto.CESSAmount,
                    NetTaxLiability = dto.NetTaxLiability,

                    ReturnStatus = dto.ReturnStatus,
                    VersionNumber = 1,

                    IsActive = dto.IsActive,
                    IsDeleted = false,

                    CreatedAt = DateTime.Now,
                    CreatedBy = GetUserId()
                };

                await _context.GSTReturns.AddAsync(
                    entity, cancellationToken);

                await _context.SaveChangesAsync(cancellationToken);

                return MapToResponse(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating GST return.");
                throw;
            }
        }

        // UPDATE GST RETURN
        public async Task<GSTReturnResponseDto?> UpdateAsync(
            long id,
            GSTReturnUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = await GetQuery()
                    .FirstOrDefaultAsync(
                        x => x.GSTReturnId == id,
                        cancellationToken);

                if (entity == null)
                    return null;

                ValidateReturn(dto);

                entity.ClientId = dto.ClientId;
                entity.GSTRegistrationId = dto.GSTRegistrationId;
                entity.FinancialYearId = dto.FinancialYearId;

                entity.ReturnType = dto.ReturnType.Trim().ToUpperInvariant();
                entity.ReturnPeriod = dto.ReturnPeriod.Trim();
                entity.DueDate = dto.DueDate?.Date;

                entity.TotalInvoices = dto.TotalInvoices;
                entity.TaxableValue = dto.TaxableValue;
                entity.IGSTAmount = dto.IGSTAmount;
                entity.CGSTAmount = dto.CGSTAmount;
                entity.SGSTAmount = dto.SGSTAmount;
                entity.CESSAmount = dto.CESSAmount;
                entity.NetTaxLiability = dto.NetTaxLiability;

                entity.ReturnStatus = dto.ReturnStatus;
                entity.IsActive = dto.IsActive;

                entity.VersionNumber++;
                entity.UpdatedAt = DateTime.Now;
                entity.UpdatedBy = GetUserId();

                await _context.SaveChangesAsync(cancellationToken);

                return MapToResponse(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error updating GST return {Id}.", id);
                throw;
            }
        }

        // SOFT DELETE GST RETURN
        public async Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = await GetQuery()
                    .FirstOrDefaultAsync(
                        x => x.GSTReturnId == id,
                        cancellationToken);

                if (entity == null)
                    return false;

                entity.IsDeleted = true;
                entity.IsActive = false;
                entity.UpdatedAt = DateTime.Now;
                entity.UpdatedBy = GetUserId();

                await _context.SaveChangesAsync(cancellationToken);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error deleting GST return {Id}.", id);
                throw;
            }
        }

        // MAP ENTITY TO RESPONSE DTO
        private static GSTReturnResponseDto MapToResponse(
            GSTReturn entity)
        {
            return new GSTReturnResponseDto
            {
                GSTReturnId = entity.GSTReturnId,
                TenantId = entity.TenantId,
                ClientId = entity.ClientId,
                GSTRegistrationId = entity.GSTRegistrationId,
                FinancialYearId = entity.FinancialYearId,

                ReturnType = entity.ReturnType,
                ReturnPeriod = entity.ReturnPeriod,
                DueDate = entity.DueDate,

                TotalInvoices = entity.TotalInvoices,
                TaxableValue = entity.TaxableValue,
                IGSTAmount = entity.IGSTAmount,
                CGSTAmount = entity.CGSTAmount,
                SGSTAmount = entity.SGSTAmount,
                CESSAmount = entity.CESSAmount,
                NetTaxLiability = entity.NetTaxLiability,

                ReturnStatus = entity.ReturnStatus,
                VersionNumber = entity.VersionNumber,

                PreparedBy = entity.PreparedBy,
                PreparedAt = entity.PreparedAt,
                SubmittedForReviewAt = entity.SubmittedForReviewAt,
                ApprovedBy = entity.ApprovedBy,
                ApprovedAt = entity.ApprovedAt,

                IsActive = entity.IsActive,
                IsDeleted = entity.IsDeleted,

                CreatedAt = entity.CreatedAt,
                CreatedBy = entity.CreatedBy,
                UpdatedAt = entity.UpdatedAt,
                UpdatedBy = entity.UpdatedBy
            };
        }
    }
}
