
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
        public async Task<TenantModuleResponseDto> CreateAsync(
            TenantModuleCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var moduleName = dto.ModuleName.Trim();

            var existing = await _context.TenantModules
                .FirstOrDefaultAsync(
                    x => x.ModuleName == moduleName,
                    cancellationToken);

            if (existing != null)
            {
                if (!existing.IsDeleted)
                {
                    throw new InvalidOperationException(
                        "This module already exists.");
                }

                // Reactivate soft-deleted module
                existing.IsDeleted = false;
                existing.UpdatedAt = DateTime.UtcNow;
                existing.UpdatedBy = GetCurrentUserId();

                await _context.SaveChangesAsync(cancellationToken);

                return MapToResponse(existing);
            }

            var entity = new TenantModule
            {
                TenantId = GetCurrentTenantId(),
                ModuleName = moduleName,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = GetCurrentUserId()
            };

            _context.TenantModules.Add(entity);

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
        public async Task<bool> UpdateStatusAsync(
            int id,
            bool isActive,
            CancellationToken cancellationToken = default)
        {
            // Modules table does not currently contain IsActive.
            // Status update cannot be implemented until IsActive
            // is added to both Entity and SQL table.

            throw new NotSupportedException(
                "IsActive column is not available in the Modules table.");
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
            return _context.Set<TenantModule>()
                .Where(x => !x.IsDeleted);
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
    }
}
