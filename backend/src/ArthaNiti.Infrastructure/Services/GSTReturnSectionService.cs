using System.Security.Claims;
using ArthaNiti.Application.DTOs.GSTReturnSections;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace ArthaNiti.Infrastructure.Services
{
    public class GSTReturnSectionService : IGSTReturnSectionService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GSTReturnSectionService(
            ArthaNitiDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        // Get TenantId from logged-in user
        private int GetTenantId()
        {
            var tenantClaim = _httpContextAccessor.HttpContext?
                .User.FindFirst("TenantId")?.Value;

            if (string.IsNullOrWhiteSpace(tenantClaim) ||
                !int.TryParse(tenantClaim, out int tenantId))
            {
                throw new UnauthorizedAccessException(
                    "TenantId not found in authenticated user claims.");
            }

            return tenantId;
        }

        // Get logged-in user ID
        private string? GetUserId()
        {
            return _httpContextAccessor.HttpContext?
                .User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

        // Map Entity to Response DTO
        private static GSTReturnSectionResponseDto MapToResponse(
            GSTReturnSection entity)
        {
            return new GSTReturnSectionResponseDto
            {
                GSTReturnSectionId = entity.GSTReturnSectionId,
                TenantId = entity.TenantId,
                GSTReturnId = entity.GSTReturnId,
                SectionCode = entity.SectionCode,
                SectionName = entity.SectionName,
                SupplyType = entity.SupplyType,
                TotalRecords = entity.TotalRecords,
                TaxableValue = entity.TaxableValue,
                IGSTAmount = entity.IGSTAmount,
                CGSTAmount = entity.CGSTAmount,
                SGSTAmount = entity.SGSTAmount,
                CESSAmount = entity.CESSAmount,
                OtherDetails = entity.OtherDetails,
                IsActive = entity.IsActive,
                IsDeleted = entity.IsDeleted,
                CreatedAt = entity.CreatedAt,
                CreatedBy = entity.CreatedBy,
                UpdatedAt = entity.UpdatedAt,
                UpdatedBy = entity.UpdatedBy
            };
        }

        // GET: All GST Return Sections
        public async Task<List<GSTReturnSectionResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            int tenantId = GetTenantId();

            var sections = await _context.GSTReturnSections
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    !x.IsDeleted)
                .OrderByDescending(x => x.GSTReturnSectionId)
                .ToListAsync(cancellationToken);

            return sections.Select(MapToResponse).ToList();
        }

        // GET: GST Return Section By ID
        public async Task<GSTReturnSectionResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            int tenantId = GetTenantId();

            var section = await _context.GSTReturnSections
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.GSTReturnSectionId == id &&
                         x.TenantId == tenantId &&
                         !x.IsDeleted,
                    cancellationToken);

            if (section == null)
                return null;

            return MapToResponse(section);
        }

        // POST: Create GST Return Section
        public async Task<GSTReturnSectionResponseDto> CreateAsync(
            GSTReturnSectionCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            int tenantId = GetTenantId();
            string? userId = GetUserId();

            if (string.IsNullOrWhiteSpace(dto.SectionCode))
                throw new ArgumentException("Section Code is required.");

            if (dto.GSTReturnId <= 0)
                throw new ArgumentException("Valid GST Return ID is required.");

            if (dto.TotalRecords < 0 ||
                dto.TaxableValue < 0 ||
                dto.IGSTAmount < 0 ||
                dto.CGSTAmount < 0 ||
                dto.SGSTAmount < 0 ||
                dto.CESSAmount < 0)
            {
                throw new ArgumentException(
                    "Record count and tax amounts cannot be negative.");
            }

            var section = new GSTReturnSection
            {
                TenantId = tenantId,
                GSTReturnId = dto.GSTReturnId,
                SectionCode = dto.SectionCode.Trim(),
                SectionName = dto.SectionName?.Trim(),
                SupplyType = dto.SupplyType?.Trim(),
                TotalRecords = dto.TotalRecords,
                TaxableValue = dto.TaxableValue,
                IGSTAmount = dto.IGSTAmount,
                CGSTAmount = dto.CGSTAmount,
                SGSTAmount = dto.SGSTAmount,
                CESSAmount = dto.CESSAmount,
                OtherDetails = dto.OtherDetails,
                IsActive = dto.IsActive,
                IsDeleted = false,
                CreatedAt = DateTime.Now,
                CreatedBy = userId
            };

            await _context.GSTReturnSections.AddAsync(
                section, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            return MapToResponse(section);
        }

        // PUT: Update GST Return Section
        public async Task<GSTReturnSectionResponseDto> UpdateAsync(
            int id,
            GSTReturnSectionUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            int tenantId = GetTenantId();
            string? userId = GetUserId();

            if (string.IsNullOrWhiteSpace(dto.SectionCode))
                throw new ArgumentException("Section Code is required.");

            if (dto.GSTReturnId <= 0)
                throw new ArgumentException("Valid GST Return ID is required.");

            if (dto.TotalRecords < 0 ||
                dto.TaxableValue < 0 ||
                dto.IGSTAmount < 0 ||
                dto.CGSTAmount < 0 ||
                dto.SGSTAmount < 0 ||
                dto.CESSAmount < 0)
            {
                throw new ArgumentException(
                    "Record count and tax amounts cannot be negative.");
            }

            var section = await _context.GSTReturnSections
                .FirstOrDefaultAsync(
                    x => x.GSTReturnSectionId == id &&
                         x.TenantId == tenantId &&
                         !x.IsDeleted,
                    cancellationToken);

            if (section == null)
                throw new KeyNotFoundException(
                    "GST Return Section not found.");

            section.GSTReturnId = dto.GSTReturnId;
            section.SectionCode = dto.SectionCode.Trim();
            section.SectionName = dto.SectionName?.Trim();
            section.SupplyType = dto.SupplyType?.Trim();
            section.TotalRecords = dto.TotalRecords;
            section.TaxableValue = dto.TaxableValue;
            section.IGSTAmount = dto.IGSTAmount;
            section.CGSTAmount = dto.CGSTAmount;
            section.SGSTAmount = dto.SGSTAmount;
            section.CESSAmount = dto.CESSAmount;
            section.OtherDetails = dto.OtherDetails;
            section.IsActive = dto.IsActive;
            section.UpdatedAt = DateTime.Now;
            section.UpdatedBy = userId;

            await _context.SaveChangesAsync(cancellationToken);

            return MapToResponse(section);
        }

        // DELETE: Soft Delete GST Return Section
        public async Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            int tenantId = GetTenantId();
            string? userId = GetUserId();

            var section = await _context.GSTReturnSections
                .FirstOrDefaultAsync(
                    x => x.GSTReturnSectionId == id &&
                         x.TenantId == tenantId &&
                         !x.IsDeleted,
                    cancellationToken);

            if (section == null)
                return false;

            section.IsDeleted = true;
            section.IsActive = false;
            section.UpdatedAt = DateTime.Now;
            section.UpdatedBy = userId;

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}