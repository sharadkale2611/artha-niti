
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
    public class TenantModuleService : ITenantModuleService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TenantModuleService(
            ArthaNitiDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        // GET ALL
        public async Task<List<TenantModuleResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var entities = await GetTenantModules()
                .AsNoTracking()
                .OrderBy(x => x.ModuleId)
                .ToListAsync(cancellationToken);

            return entities.Select(MapToResponse).ToList();
        }

        // GET BY ID
        public async Task<TenantModuleResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var entity = await GetTenantModules()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.ModuleId == id,
                    cancellationToken);

            return entity == null ? null : MapToResponse(entity);
        }

        // CREATE
        public Task<TenantModuleResponseDto> CreateAsync(
    TenantModuleCreateDto dto,
    CancellationToken cancellationToken = default)
        {
            return CreateForTenantAsync(
                GetCurrentTenantId(),
                dto,
                cancellationToken);
        }

        public async Task<TenantModuleResponseDto> CreateForTenantAsync(
            int tenantId,
            TenantModuleCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (tenantId <= 0)
                throw new ArgumentOutOfRangeException(nameof(tenantId));

            var moduleName = dto.ModuleName?.Trim();

            if (string.IsNullOrWhiteSpace(moduleName) || moduleName.Length > 100)
            {
                throw new System.ComponentModel.DataAnnotations.ValidationException(
                    "Module name must contain between 1 and 100 characters.");
            }

            var userId = GetCurrentUserId();

            // Include soft-deleted rows so the same tenant can restore its module.
            var entity = await _context.TenantModules
                .FirstOrDefaultAsync(
                    x => x.TenantId == tenantId && x.ModuleName == moduleName,
                    cancellationToken);

            if (entity is null)
            {
                entity = new TenantModule
                {
                    TenantId = tenantId,
                    ModuleName = moduleName,
                    IsActive = dto.IsActive,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId
                };

                _context.TenantModules.Add(entity);
            }
            else if (entity.IsDeleted)
            {
                entity.IsDeleted = false;
                entity.IsActive = dto.IsActive;
                entity.UpdatedAt = DateTime.UtcNow;
                entity.UpdatedBy = userId;
            }
            else
            {
                throw new InvalidOperationException(
                    "This module already exists for this tenant.");
            }

            await _context.SaveChangesAsync(cancellationToken);
            return MapToResponse(entity);
        }

        // UPDATE
        //public async Task<bool> UpdateAsync(
        //    int id,
        //    TenantModuleUpdateDto dto,
        //    CancellationToken cancellationToken = default)
        //{
        //    ArgumentNullException.ThrowIfNull(dto);

        //    var moduleName = dto.ModuleName.Trim();

        //    var duplicate = await GetTenantModules()
        //        .AnyAsync(
        //            x => x.ModuleId != id &&
        //                 x.ModuleName == moduleName,
        //            cancellationToken);

        //    if (duplicate)
        //    {
        //        throw new InvalidOperationException(
        //            "Another module with this name already exists.");
        //    }

        //    var userId = GetCurrentUserId();
        //    var updatedAt = DateTime.UtcNow;

        //    var affectedRows = await GetTenantModules()
        //        .Where(x => x.ModuleId == id)
        //        .ExecuteUpdateAsync(setters => setters
        //            .SetProperty(x => x.ModuleName, moduleName)
        //            .SetProperty(x => x.UpdatedAt, updatedAt)
        //            .SetProperty(x => x.UpdatedBy, userId),
        //            cancellationToken);

        //    return affectedRows > 0;
        //}
        // UPDATE
        public async Task<bool> UpdateAsync(
            int id,
            TenantModuleUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var moduleName = dto.ModuleName.Trim();

            var duplicate = await GetTenantModules()
                .AnyAsync(
                    x => x.ModuleId != id &&
                         x.ModuleName == moduleName,
                    cancellationToken);

            if (duplicate)
            {
                throw new InvalidOperationException(
                    "Another module with this name already exists.");
            }

            var userId = GetCurrentUserId();
            var updatedAt = DateTime.UtcNow;

            var affectedRows = await GetTenantModules()
                .Where(x => x.ModuleId == id)
                .ExecuteUpdateAsync(setters =>
                {
                    setters.SetProperty(x => x.ModuleName, moduleName);
                    setters.SetProperty(x => x.UpdatedAt, updatedAt);
                    setters.SetProperty(x => x.UpdatedBy, userId);

                    if (dto.IsActive.HasValue)
                    {
                        setters.SetProperty(x => x.IsActive, dto.IsActive.Value);
                    }
                }, cancellationToken);

            return affectedRows > 0;
        }

        // UPDATE STATUS
        //public async Task<bool> UpdateStatusAsync(
        //    int id,
        //    bool isActive,
        //    CancellationToken cancellationToken = default)
        //{
        //    // Modules table does not currently contain IsActive.
        //    // Status update cannot be implemented until IsActive
        //    // is added to both Entity and SQL table.

        //    throw new NotSupportedException(
        //        "IsActive column is not available in the Modules table.");
        //}
        // UPDATE CURRENT TENANT MODULE STATUS
        public async Task<bool> UpdateStatusAsync(
            int id,
            bool isActive,
            CancellationToken cancellationToken = default)
        {
            var userId = GetCurrentUserId();
            var updatedAt = DateTime.UtcNow;

            var affectedRows = await GetTenantModules()
                .Where(x => x.ModuleId == id)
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

            var affectedRows = await GetTenantModules()
                .Where(x => x.ModuleId == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.IsDeleted, true)
                    .SetProperty(x => x.UpdatedAt, updatedAt)
                    .SetProperty(x => x.UpdatedBy, userId),
                    cancellationToken);

            return affectedRows > 0;
        }

        // GET MODULES
        private IQueryable<TenantModule> GetTenantModules()
        {
            var tenantId = GetCurrentTenantId();

            return _context.TenantModules
                .Where(x => x.TenantId == tenantId && !x.IsDeleted);
        }

        //TenantId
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
        private static TenantModuleResponseDto MapToResponse(
            TenantModule entity)
        {
            return new TenantModuleResponseDto
            {
                ModuleId = entity.ModuleId,
                TenantId = entity.TenantId,
                ModuleName = entity.ModuleName,
                IsActive=entity.IsActive,
                IsDeleted = entity.IsDeleted,
                CreatedAt = entity.CreatedAt,
                CreatedBy = entity.CreatedBy,
                UpdatedAt = entity.UpdatedAt,
                UpdatedBy = entity.UpdatedBy
            };
        }

        // GET MODULES BY TENANT ID - SUPER ADMIN
        public async Task<List<TenantModuleResponseDto>> GetByTenantIdAsync(
            int tenantId,
            CancellationToken cancellationToken = default)
        {
            EnsureSuperAdmin();

            if (tenantId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(tenantId));
            }

            var entities = await _context.TenantModules
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    !x.IsDeleted)
                .OrderBy(x => x.ModuleId)
                .ToListAsync(cancellationToken);

            return entities.Select(MapToResponse).ToList();
        }

        // UPDATE TENANT MODULE STATUS - SUPER ADMIN
        public async Task<bool> UpdateTenantModuleStatusAsync(
            int tenantId,
            int moduleId,
            bool isActive,
            CancellationToken cancellationToken = default)
        {
            EnsureSuperAdmin();

            if (tenantId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(tenantId));
            }

            if (moduleId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(moduleId));
            }

            var userId = GetCurrentUserId();
            var updatedAt = DateTime.UtcNow;

            var affectedRows = await _context.TenantModules
                .Where(x =>
                    x.TenantId == tenantId &&
                    x.ModuleId == moduleId &&
                    !x.IsDeleted)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.IsActive, isActive)
                    .SetProperty(x => x.UpdatedAt, updatedAt)
                    .SetProperty(x => x.UpdatedBy, userId),
                    cancellationToken);

            return affectedRows > 0;
        }
        // VALIDATE SUPER ADMIN
        private void EnsureSuperAdmin()
        {
            var user = _httpContextAccessor.HttpContext?.User;

            if (user?.Identity?.IsAuthenticated != true ||
                !user.IsInRole("SuperAdmin"))
            {
                throw new UnauthorizedAccessException(
                    "Only SuperAdmin can manage tenant module overrides.");
            }
        }
    }
}
