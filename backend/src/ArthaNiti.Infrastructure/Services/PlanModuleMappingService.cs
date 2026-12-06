
using ArthaNiti.Application.DTOs;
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
    public class PlanModuleMappingService : IPlanModuleMappingService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PlanModuleMappingService(
            ArthaNitiDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        // GET ALL
        public async Task<List<PlanModuleMappingResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var entities = await GetPlanModuleMappings()
                .AsNoTracking()
                .OrderBy(x => x.PlanModuleMappingId)
                .ToListAsync(cancellationToken);

            return entities.Select(MapToResponse).ToList();
        }

        // GET BY ID
        public async Task<PlanModuleMappingResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var entity = await GetPlanModuleMappings()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.PlanModuleMappingId == id,
                    cancellationToken);

            return entity == null ? null : MapToResponse(entity);
        }

        // CREATE
        public async Task<PlanModuleMappingResponseDto> CreateAsync(
            PlanModuleMappingCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var tenantId = GetCurrentTenantId();

            // CHECK EXISTING PLAN AND MODULE MAPPING
            var existing = await _context.PlanModuleMappings
                .FirstOrDefaultAsync(
                    x => x.TenantId == tenantId &&
                         x.SubscriptionPlanId == dto.SubscriptionPlanId &&
                         x.ModuleId == dto.ModuleId,
                    cancellationToken);

            if (existing != null)
            {
                if (!existing.IsDeleted)
                {
                    throw new InvalidOperationException(
                        "Plan module mapping already exists for this Subscription Plan and Module.");
                }

                // REACTIVATE SOFT-DELETED RECORD
                existing.IsDeleted = false;
                existing.IsActive = true;
                existing.IsIncluded = dto.IsIncluded;

                existing.UpdatedAt = DateTime.UtcNow;
                existing.UpdatedBy = GetCurrentUserId();

                await _context.SaveChangesAsync(cancellationToken);

                return MapToResponse(existing);
            }

            var entity = new PlanModuleMapping
            {
                TenantId = tenantId,
                SubscriptionPlanId = dto.SubscriptionPlanId,
                ModuleId = dto.ModuleId,

                IsIncluded = dto.IsIncluded,

                IsActive = true,
                IsDeleted = false,

                CreatedAt = DateTime.UtcNow,
                CreatedBy = GetCurrentUserId()
            };

            _context.PlanModuleMappings.Add(entity);

            await _context.SaveChangesAsync(cancellationToken);

            return MapToResponse(entity);
        }

        // UPDATE
        public async Task<PlanModuleMappingResponseDto?> UpdateAsync(
            int id,
            PlanModuleMappingUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var tenantId = GetCurrentTenantId();
            var userId = GetCurrentUserId();
            var updatedAt = DateTime.UtcNow;

            // GET EXISTING RECORD
            var entity = await GetPlanModuleMappings()
                .FirstOrDefaultAsync(
                    x => x.PlanModuleMappingId == id,
                    cancellationToken);

            if (entity == null)
                return null;

            // CHECK DUPLICATE PLAN AND MODULE
            var duplicate = await GetPlanModuleMappings()
                .AnyAsync(
                    x => x.PlanModuleMappingId != id &&
                         x.TenantId == tenantId &&
                         x.SubscriptionPlanId == dto.SubscriptionPlanId &&
                         x.ModuleId == dto.ModuleId,
                    cancellationToken);

            if (duplicate)
            {
                throw new InvalidOperationException(
                    "Plan module mapping already exists for this Subscription Plan and Module.");
            }

            // UPDATE MAPPING
            entity.SubscriptionPlanId = dto.SubscriptionPlanId;
            entity.ModuleId = dto.ModuleId;

            entity.IsIncluded = dto.IsIncluded;
            entity.IsActive = dto.IsActive;

            entity.UpdatedAt = updatedAt;
            entity.UpdatedBy = userId;

            await _context.SaveChangesAsync(cancellationToken);

            return MapToResponse(entity);
        }

        // UPDATE STATUS
        public async Task<bool> UpdateStatusAsync(
            int id,
            bool isActive,
            CancellationToken cancellationToken = default)
        {
            var userId = GetCurrentUserId();
            var updatedAt = DateTime.UtcNow;

            var affectedRows = await GetPlanModuleMappings()
                .Where(x => x.PlanModuleMappingId == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.IsActive, isActive)
                    .SetProperty(x => x.UpdatedAt, updatedAt)
                    .SetProperty(x => x.UpdatedBy, userId),
                    cancellationToken);

            return affectedRows > 0;
        }

        // SOFT DELETE
        public async Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var userId = GetCurrentUserId();
            var updatedAt = DateTime.UtcNow;

            var affectedRows = await GetPlanModuleMappings()
                .Where(x => x.PlanModuleMappingId == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.IsDeleted, true)
                    .SetProperty(x => x.IsActive, false)
                    .SetProperty(x => x.UpdatedAt, updatedAt)
                    .SetProperty(x => x.UpdatedBy, userId),
                    cancellationToken);

            return affectedRows > 0;
        }

        // GET PLAN MODULE MAPPINGS
        private IQueryable<PlanModuleMapping> GetPlanModuleMappings()
        {
            return _context.Set<PlanModuleMapping>()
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
        private static PlanModuleMappingResponseDto MapToResponse(
            PlanModuleMapping entity)
        {
            return new PlanModuleMappingResponseDto
            {
                PlanModuleMappingId = entity.PlanModuleMappingId,

                TenantId = entity.TenantId,
                SubscriptionPlanId = entity.SubscriptionPlanId,
                ModuleId = entity.ModuleId,

                IsIncluded = entity.IsIncluded,

                IsActive = entity.IsActive,
                IsDeleted = entity.IsDeleted,

                CreatedAt = entity.CreatedAt,
                CreatedBy = entity.CreatedBy,

                UpdatedAt = entity.UpdatedAt,
                UpdatedBy = entity.UpdatedBy
            };
        }

        // GET BY SUBSCRIPTION PLAN
        public async Task<List<PlanModuleMappingResponseDto>> GetByPlanAsync(
            int subscriptionPlanId,
            CancellationToken cancellationToken = default)
        {
            var tenantId = GetCurrentTenantId();

            var records = await _context.PlanModuleMappings
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    x.SubscriptionPlanId == subscriptionPlanId &&
                    !x.IsDeleted)
                .OrderBy(x => x.ModuleId)
                .ToListAsync(cancellationToken);

            return records.Select(MapToResponse).ToList();
        }
    }
}
