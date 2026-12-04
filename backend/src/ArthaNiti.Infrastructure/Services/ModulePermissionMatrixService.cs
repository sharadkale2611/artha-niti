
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
    public class ModulePermissionMatrixService : IModulePermissionMatrixService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ModulePermissionMatrixService(
            ArthaNitiDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        // GET ALL
        public async Task<List<ModulePermissionMatrixResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var entities = await GetModulePermissionMatrix()
                .AsNoTracking()
                .OrderBy(x => x.MatrixId)
                .ToListAsync(cancellationToken);

            return entities.Select(MapToResponse).ToList();
        }

        // GET BY ID
        public async Task<ModulePermissionMatrixResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var entity = await GetModulePermissionMatrix()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.MatrixId == id,
                    cancellationToken);

            return entity == null ? null : MapToResponse(entity);
        }

        // CREATE
        public async Task<ModulePermissionMatrixResponseDto> CreateAsync(
            ModulePermissionMatrixCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);
            if (!HasAnyPermission(dto))
            {
                throw new InvalidOperationException(
                    "At least one permission must be selected for a module.");
            }

            var tenantId = GetCurrentTenantId();

            var existing = await _context.ModulePermissionMatrixs
                .FirstOrDefaultAsync(
                    x => x.TenantId == tenantId &&
                         x.RoleId == dto.RoleId &&
                         x.ModuleId == dto.ModuleId,
                    cancellationToken);

            if (existing != null)
            {
                if (!existing.IsDeleted)
                {
                    throw new InvalidOperationException(
                        "Permission matrix already exists for this Role and Module.");
                }

                // REACTIVATE SOFT-DELETED RECORD
                existing.IsDeleted = false;
                existing.IsActive = true;

                existing.CanView = dto.CanView;
                existing.CanCreate = dto.CanCreate;
                existing.CanEdit = dto.CanEdit;
                existing.CanDelete = dto.CanDelete;
                existing.CanApprove = dto.CanApprove;

                existing.UpdatedAt = DateTime.UtcNow;
                existing.UpdatedBy = GetCurrentUserId();

                await _context.SaveChangesAsync(cancellationToken);

                return MapToResponse(existing);
            }

            var entity = new ModulePermissionMatrix
            {
                TenantId = tenantId,
                RoleId = dto.RoleId,
                ModuleId = dto.ModuleId,

                CanView = dto.CanView,
                CanCreate = dto.CanCreate,
                CanEdit = dto.CanEdit,
                CanDelete = dto.CanDelete,
                CanApprove = dto.CanApprove,

                IsActive = true,
                IsDeleted = false,

                CreatedAt = DateTime.UtcNow,
                CreatedBy = GetCurrentUserId()
            };

            _context.ModulePermissionMatrixs.Add(entity);

            await _context.SaveChangesAsync(cancellationToken);

            return MapToResponse(entity);
        }

        // UPDATE
        //public async Task<ModulePermissionMatrixResponseDto?> UpdateAsync(
        //    int id,
        //    ModulePermissionMatrixUpdateDto dto,
        //    CancellationToken cancellationToken = default)
        //{
        //    ArgumentNullException.ThrowIfNull(dto);

        //    var tenantId = GetCurrentTenantId();

        //    var duplicate = await GetModulePermissionMatrix()
        //        .AnyAsync(
        //            x => x.MatrixId != id &&
        //                 x.TenantId == tenantId &&
        //                 x.RoleId == dto.RoleId &&
        //                 x.ModuleId == dto.ModuleId,
        //            cancellationToken);

        //    if (duplicate)
        //    {
        //        throw new InvalidOperationException(
        //            "Permission matrix already exists for this Role and Module.");
        //    }

        //    var userId = GetCurrentUserId();
        //    var updatedAt = DateTime.UtcNow;

        //    var affectedRows = await GetModulePermissionMatrix()
        //        .Where(x => x.MatrixId == id)
        //        .ExecuteUpdateAsync(setters =>
        //        {
        //            setters.SetProperty(x => x.RoleId, dto.RoleId);
        //            setters.SetProperty(x => x.ModuleId, dto.ModuleId);

        //            setters.SetProperty(x => x.CanView, dto.CanView);
        //            setters.SetProperty(x => x.CanCreate, dto.CanCreate);
        //            setters.SetProperty(x => x.CanEdit, dto.CanEdit);
        //            setters.SetProperty(x => x.CanDelete, dto.CanDelete);
        //            setters.SetProperty(x => x.CanApprove, dto.CanApprove);

        //            setters.SetProperty(x => x.IsActive, dto.IsActive);

        //            setters.SetProperty(x => x.UpdatedAt, updatedAt);
        //            setters.SetProperty(x => x.UpdatedBy, userId);
        //        }, cancellationToken);

        //    if (affectedRows == 0)
        //        return null;

        //    return await GetByIdAsync(id, cancellationToken);
        //}

        //update
        
public async Task<ModulePermissionMatrixResponseDto?> UpdateAsync(
    int id,
    ModulePermissionMatrixUpdateDto dto,
    CancellationToken cancellationToken = default)
{
    ArgumentNullException.ThrowIfNull(dto);

    var tenantId = GetCurrentTenantId();
    var userId = GetCurrentUserId();
    var updatedAt = DateTime.UtcNow;

    // GET EXISTING RECORD
    var entity = await GetModulePermissionMatrix()
        .FirstOrDefaultAsync(
            x => x.MatrixId == id,
            cancellationToken);

    if (entity == null)
        return null;

    // CHECK WHETHER ANY PERMISSION IS SELECTED
    if (!HasAnyPermission(dto))
    {
        // SOFT DELETE WHEN ALL PERMISSIONS ARE FALSE
        entity.IsDeleted = true;
        entity.IsActive = false;
        entity.UpdatedAt = updatedAt;
        entity.UpdatedBy = userId;

        await _context.SaveChangesAsync(cancellationToken);

        return MapToResponse(entity);
    }

    // CHECK DUPLICATE ROLE AND MODULE
    var duplicate = await GetModulePermissionMatrix()
        .AnyAsync(
            x => x.MatrixId != id &&
                 x.TenantId == tenantId &&
                 x.RoleId == dto.RoleId &&
                 x.ModuleId == dto.ModuleId,
            cancellationToken);

    if (duplicate)
    {
        throw new InvalidOperationException(
            "Permission matrix already exists for this Role and Module.");
    }

    // UPDATE PERMISSIONS
    entity.RoleId = dto.RoleId;
    entity.ModuleId = dto.ModuleId;

    entity.CanView = dto.CanView;
    entity.CanCreate = dto.CanCreate;
    entity.CanEdit = dto.CanEdit;
    entity.CanDelete = dto.CanDelete;
    entity.CanApprove = dto.CanApprove;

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

            var affectedRows = await GetModulePermissionMatrix()
                .Where(x => x.MatrixId == id)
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

            var affectedRows = await GetModulePermissionMatrix()
                .Where(x => x.MatrixId == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.IsDeleted, true)
                    .SetProperty(x => x.IsActive, false)
                    .SetProperty(x => x.UpdatedAt, updatedAt)
                    .SetProperty(x => x.UpdatedBy, userId),
                    cancellationToken);

            return affectedRows > 0;
        }

        // GET MODULE PERMISSION MATRIX
        private IQueryable<ModulePermissionMatrix> GetModulePermissionMatrix()
        {
            return _context.Set<ModulePermissionMatrix>()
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
        private static ModulePermissionMatrixResponseDto MapToResponse(
            ModulePermissionMatrix entity)
        {
            return new ModulePermissionMatrixResponseDto
            {
                MatrixId = entity.MatrixId,

                TenantId = entity.TenantId,
                RoleId = entity.RoleId,
                ModuleId = entity.ModuleId,

                CanView = entity.CanView,
                CanCreate = entity.CanCreate,
                CanEdit = entity.CanEdit,
                CanDelete = entity.CanDelete,
                CanApprove = entity.CanApprove,

                IsActive = entity.IsActive,
                IsDeleted = entity.IsDeleted,

                CreatedAt = entity.CreatedAt,
                CreatedBy = entity.CreatedBy,

                UpdatedAt = entity.UpdatedAt,
                UpdatedBy = entity.UpdatedBy
            };
        }

        public async Task<List<ModulePermissionMatrixResponseDto>> GetByRoleAsync(int roleId, CancellationToken cancellationToken = default)
        {
            var tenantId = GetCurrentTenantId();

            var records = await _context.ModulePermissionMatrixs
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    x.RoleId == roleId &&
                    !x.IsDeleted)
                .ToListAsync(cancellationToken);

            return records.Select(MapToResponse).ToList();
        }
        private static bool HasAnyPermission(
    ModulePermissionMatrixCreateDto dto)
        {
            return dto.CanView ||
                   dto.CanCreate ||
                   dto.CanEdit ||
                   dto.CanDelete ||
                   dto.CanApprove;
        }

        private static bool HasAnyPermission(
            ModulePermissionMatrixUpdateDto dto)
        {
            return dto.CanView ||
                   dto.CanCreate ||
                   dto.CanEdit ||
                   dto.CanDelete ||
                   dto.CanApprove;
        }
    }
}
