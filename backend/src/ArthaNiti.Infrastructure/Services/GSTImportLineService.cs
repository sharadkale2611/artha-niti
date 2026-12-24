
using ArthaNiti.Application.DTOs.GSTImportLines;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace ArthaNiti.Infrastructure.Services
{
    public class GSTImportLineService : IGSTImportLineService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GSTImportLineService(
            ArthaNitiDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        // GET ALL
        public async Task<List<GSTImportLineResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            return await GetGSTImportLines()
                .AsNoTracking()
                .OrderBy(x => x.GSTImportLineId)
                .Select(x => new GSTImportLineResponseDto
                {
                    GSTImportLineId = x.GSTImportLineId,
                    TenantId = x.TenantId,
                    GSTImportId = x.GSTImportId,
                    SupplierGSTIN = x.SupplierGSTIN,
                    SupplierName = x.SupplierName,
                    DocumentNumber = x.DocumentNumber,
                    DocumentDate = x.DocumentDate,
                    DocumentType = x.DocumentType,
                    TaxableValue = x.TaxableValue,
                    IGSTAmount = x.IGSTAmount,
                    CGSTAmount = x.CGSTAmount,
                    SGSTAmount = x.SGSTAmount,
                    CESSAmount = x.CESSAmount,
                    TotalAmount = x.TotalAmount,
                    ValidationStatus = x.ValidationStatus,
                    ErrorMessage = x.ErrorMessage,
                    IsActive = x.IsActive,
                    IsDeleted = x.IsDeleted,
                    CreatedAt = x.CreatedAt,
                    CreatedBy = x.CreatedBy,
                    UpdatedAt = x.UpdatedAt,
                    UpdatedBy = x.UpdatedBy
                })
                .ToListAsync(cancellationToken);
        }

        // GET BY ID
        public async Task<GSTImportLineResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var entity = await GetGSTImportLines()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.GSTImportLineId == id,
                    cancellationToken);

            return entity == null ? null : MapToResponse(entity);
        }

        // CREATE
        public async Task<GSTImportLineResponseDto> CreateAsync(
            GSTImportLineCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var tenantId = GetCurrentTenantId();
            var userId = GetCurrentUserId();

            if (dto.GSTImportId <= 0)
                throw new InvalidOperationException(
                    "Valid GST Import ID is required.");

            if (dto.TaxableValue < 0 ||
                dto.IGSTAmount < 0 ||
                dto.CGSTAmount < 0 ||
                dto.SGSTAmount < 0 ||
                dto.CESSAmount < 0 ||
                dto.TotalAmount < 0)
            {
                throw new InvalidOperationException(
                    "Amount values cannot be negative.");
            }

            var entity = new GSTImportLine
            {
                TenantId = tenantId,
                GSTImportId = dto.GSTImportId,

                SupplierGSTIN = dto.SupplierGSTIN?.Trim(),
                SupplierName = dto.SupplierName?.Trim(),
                DocumentNumber = dto.DocumentNumber?.Trim(),
                DocumentDate = dto.DocumentDate,
                DocumentType = dto.DocumentType?.Trim(),

                TaxableValue = dto.TaxableValue,
                IGSTAmount = dto.IGSTAmount,
                CGSTAmount = dto.CGSTAmount,
                SGSTAmount = dto.SGSTAmount,
                CESSAmount = dto.CESSAmount,
                TotalAmount = dto.TotalAmount,

                RawData = dto.RawData,
                ValidationStatus = dto.ValidationStatus,
                ErrorMessage = dto.ErrorMessage,

                IsActive = dto.IsActive,
                IsDeleted = false,

                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            };

            _context.Set<GSTImportLine>().Add(entity);

            await _context.SaveChangesAsync(cancellationToken);

            return MapToResponse(entity);
        }

        // UPDATE
        public async Task<GSTImportLineResponseDto?> UpdateAsync(
            int id,
            GSTImportLineUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var userId = GetCurrentUserId();

            var entity = await GetGSTImportLines()
                .FirstOrDefaultAsync(
                    x => x.GSTImportLineId == id,
                    cancellationToken);

            if (entity == null)
                return null;

            if (dto.GSTImportId <= 0)
                throw new InvalidOperationException(
                    "Valid GST Import ID is required.");

            if (dto.TaxableValue < 0 ||
                dto.IGSTAmount < 0 ||
                dto.CGSTAmount < 0 ||
                dto.SGSTAmount < 0 ||
                dto.CESSAmount < 0 ||
                dto.TotalAmount < 0)
            {
                throw new InvalidOperationException(
                    "Amount values cannot be negative.");
            }

            entity.GSTImportId = dto.GSTImportId;

            entity.SupplierGSTIN = dto.SupplierGSTIN?.Trim();
            entity.SupplierName = dto.SupplierName?.Trim();
            entity.DocumentNumber = dto.DocumentNumber?.Trim();
            entity.DocumentDate = dto.DocumentDate;
            entity.DocumentType = dto.DocumentType?.Trim();

            entity.TaxableValue = dto.TaxableValue;
            entity.IGSTAmount = dto.IGSTAmount;
            entity.CGSTAmount = dto.CGSTAmount;
            entity.SGSTAmount = dto.SGSTAmount;
            entity.CESSAmount = dto.CESSAmount;
            entity.TotalAmount = dto.TotalAmount;

            entity.RawData = dto.RawData;
            entity.ValidationStatus = dto.ValidationStatus;
            entity.ErrorMessage = dto.ErrorMessage;

            entity.IsActive = dto.IsActive;

            entity.UpdatedAt = DateTime.UtcNow;
            entity.UpdatedBy = userId;

            await _context.SaveChangesAsync(cancellationToken);

            return MapToResponse(entity);
        }

        // SOFT DELETE
        public async Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var userId = GetCurrentUserId();

            var affectedRows = await GetGSTImportLines()
                .Where(x => x.GSTImportLineId == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.IsDeleted, true)
                    .SetProperty(x => x.IsActive, false)
                    .SetProperty(x => x.UpdatedAt, DateTime.UtcNow)
                    .SetProperty(x => x.UpdatedBy, userId),
                    cancellationToken);

            return affectedRows > 0;
        }

        // GET GST IMPORT LINES
        private IQueryable<GSTImportLine> GetGSTImportLines()
        {
            return _context.Set<GSTImportLine>()
                .Where(x =>
                    x.TenantId == GetCurrentTenantId() &&
                    !x.IsDeleted);
        }

        // GET CURRENT TENANT ID
        private int GetCurrentTenantId()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var claim = user?.FindFirst("TenantId")?.Value;

            if (user?.Identity?.IsAuthenticated != true ||
                !int.TryParse(claim, out var tenantId) ||
                tenantId <= 0)
            {
                throw new UnauthorizedAccessException(
                    "A valid TenantId claim is required.");
            }

            return tenantId;
        }

        // GET CURRENT USER ID
        private string GetCurrentUserId()
        {
            var user = _httpContextAccessor.HttpContext?.User;

            return user?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? user?.FindFirst("sub")?.Value
                ?? throw new UnauthorizedAccessException(
                    "The authenticated user ID is missing.");
        }

        // RESPONSE MAPPING
        private static GSTImportLineResponseDto MapToResponse(
            GSTImportLine entity)
        {
            return new GSTImportLineResponseDto
            {
                GSTImportLineId = entity.GSTImportLineId,
                TenantId = entity.TenantId,
                GSTImportId = entity.GSTImportId,

                SupplierGSTIN = entity.SupplierGSTIN,
                SupplierName = entity.SupplierName,
                DocumentNumber = entity.DocumentNumber,
                DocumentDate = entity.DocumentDate,
                DocumentType = entity.DocumentType,

                TaxableValue = entity.TaxableValue,
                IGSTAmount = entity.IGSTAmount,
                CGSTAmount = entity.CGSTAmount,
                SGSTAmount = entity.SGSTAmount,
                CESSAmount = entity.CESSAmount,
                TotalAmount = entity.TotalAmount,

                RawData = entity.RawData,
                ValidationStatus = entity.ValidationStatus,
                ErrorMessage = entity.ErrorMessage,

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
