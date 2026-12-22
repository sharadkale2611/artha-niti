
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace ArthaNiti.Infrastructure.Services
{
    public class TaxGroupService : ITaxGroupService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<TaxGroupService> _logger;

        public TaxGroupService(
            ArthaNitiDbContext context,
            IHttpContextAccessor httpContextAccessor,
            ILogger<TaxGroupService> logger)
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

        private IQueryable<TaxGroup> GetQuery()
        {
            var tenantId = GetTenantId();

            return _context.TaxGroups
                .Where(x => x.TenantId == tenantId && !x.IsDeleted);
        }

        private static void ValidateDates(
            DateTime? effectiveFrom,
            DateTime? effectiveTo)
        {
            if (effectiveFrom.HasValue && effectiveTo.HasValue
                && effectiveTo.Value.Date < effectiveFrom.Value.Date)
            {
                throw new ArgumentException(
                    "Effective To date cannot be earlier than Effective From date.");
            }
        }

        // GET ALL TAX GROUPS
        public async Task<IEnumerable<TaxGroupResponseDto>> GetAllAsync(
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
                _logger.LogError(ex, "Error retrieving tax groups.");
                throw;
            }
        }

        // GET TAX GROUP BY ID
        public async Task<TaxGroupResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = await GetQuery()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(
                        x => x.TaxGroupId == id,
                        cancellationToken);

                return entity == null ? null : MapToResponse(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving tax group {Id}.", id);
                throw;
            }
        }

        // CREATE TAX GROUP
        public async Task<TaxGroupResponseDto> CreateAsync(
            TaxGroupCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            try
            {
                ValidateDates(dto.EffectiveFrom, dto.EffectiveTo);

                var entity = new TaxGroup
                {
                    TenantId = GetTenantId(),
                    GroupName = dto.GroupName.Trim(),
                    Description = dto.Description?.Trim(),
                    EffectiveFrom = dto.EffectiveFrom?.Date,
                    EffectiveTo = dto.EffectiveTo?.Date,
                    IsActive = dto.IsActive,
                    IsDeleted = false,
                    CreatedAt = DateTime.Now,
                    CreatedBy = GetUserId()
                };

                await _context.TaxGroups.AddAsync(
                    entity, cancellationToken);

                await _context.SaveChangesAsync(cancellationToken);

                return MapToResponse(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating tax group.");
                throw;
            }
        }

        // UPDATE TAX GROUP
        public async Task<TaxGroupResponseDto?> UpdateAsync(
            int id,
            TaxGroupUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = await GetQuery()
                    .FirstOrDefaultAsync(
                        x => x.TaxGroupId == id,
                        cancellationToken);

                if (entity == null)
                    return null;

                ValidateDates(dto.EffectiveFrom, dto.EffectiveTo);

                entity.GroupName = dto.GroupName.Trim();
                entity.Description = dto.Description?.Trim();
                entity.EffectiveFrom = dto.EffectiveFrom?.Date;
                entity.EffectiveTo = dto.EffectiveTo?.Date;
                entity.IsActive = dto.IsActive;
                entity.UpdatedAt = DateTime.Now;
                entity.UpdatedBy = GetUserId();

                await _context.SaveChangesAsync(cancellationToken);

                return MapToResponse(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error updating tax group {Id}.", id);
                throw;
            }
        }

        // SOFT DELETE TAX GROUP
        public async Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = await GetQuery()
                    .FirstOrDefaultAsync(
                        x => x.TaxGroupId == id,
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
                    "Error deleting tax group {Id}.", id);
                throw;
            }
        }

        // MAP ENTITY TO RESPONSE DTO
        private static TaxGroupResponseDto MapToResponse(
            TaxGroup entity)
        {
            return new TaxGroupResponseDto
            {
                TaxGroupId = entity.TaxGroupId,
                TenantId = entity.TenantId,
                GroupName = entity.GroupName,
                Description = entity.Description,
                EffectiveFrom = entity.EffectiveFrom,
                EffectiveTo = entity.EffectiveTo,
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
