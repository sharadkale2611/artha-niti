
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
    public class TenantUser_RolesService : ITenantUser_RolesService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TenantUser_RolesService(
            ArthaNitiDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        // GET ALL
        public async Task<List<TenantUser_RolesResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var entities = await GetTenantUserRoles()
                .AsNoTracking()
                .OrderBy(x => x.TenantUserRoleId)
                .ToListAsync(cancellationToken);

            return entities.Select(MapToResponse).ToList();
        }

        // GET BY ID
        public async Task<TenantUser_RolesResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var entity = await GetTenantUserRoles()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.TenantUserRoleId == id,
                    cancellationToken);

            return entity == null ? null : MapToResponse(entity);
        }

        // CREATE
        public Task<TenantUser_RolesResponseDto> CreateAsync(
            TenantUser_RolesCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            return CreateForTenantAsync(
                GetCurrentTenantId(),
                dto,
                cancellationToken);
        }

        // CREATE FOR TENANT
        public async Task<TenantUser_RolesResponseDto> CreateForTenantAsync(
            int tenantId,
            TenantUser_RolesCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (tenantId <= 0)
                throw new ArgumentOutOfRangeException(nameof(tenantId));

            if (dto.TenantUserId <= 0 || dto.TenantRoleId <= 0)
            {
                throw new ArgumentException(
                    "Valid TenantUserId and TenantRoleId are required.");
            }

            var userId = GetCurrentUserId();

            // Check existing assignment including deleted records
            var entity = await _context.TenantUser_Roles
                .FirstOrDefaultAsync(
                    x => x.TenantId == tenantId &&
                         x.TenantUserId == dto.TenantUserId &&
                         x.TenantRoleId == dto.TenantRoleId,
                    cancellationToken);

            if (entity != null && !entity.IsDeleted)
            {
                throw new InvalidOperationException(
                    "This role is already assigned to this tenant user.");
            }

            if (entity != null && entity.IsDeleted)
            {
                // RESTORE DELETED ASSIGNMENT
                entity.IsDeleted = false;
                entity.IsActive = dto.IsActive;
                entity.UpdatedAt = DateTime.UtcNow;
                entity.UpdatedBy = userId;
            }
            else
            {
                entity = new TenantUser_Roles
                {
                    TenantId = tenantId,
                    TenantUserId = dto.TenantUserId,
                    TenantRoleId = dto.TenantRoleId,
                    IsActive = dto.IsActive,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId
                };

                _context.TenantUser_Roles.Add(entity);
            }

            await _context.SaveChangesAsync(cancellationToken);

            return MapToResponse(entity);
        }

        // UPDATE
        public async Task<bool> UpdateAsync(
            int id,
            TenantUser_RolesUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (dto.TenantUserId <= 0 || dto.TenantRoleId <= 0)
            {
                throw new ArgumentException(
                    "Valid TenantUserId and TenantRoleId are required.");
            }

            var entity = await GetTenantUserRoles()
                .FirstOrDefaultAsync(
                    x => x.TenantUserRoleId == id,
                    cancellationToken);

            if (entity == null)
                return false;

            // CHECK DUPLICATE ASSIGNMENT
            var duplicate = await GetTenantUserRoles()
                .AnyAsync(
                    x => x.TenantUserRoleId != id &&
                         x.TenantUserId == dto.TenantUserId &&
                         x.TenantRoleId == dto.TenantRoleId,
                    cancellationToken);

            if (duplicate)
            {
                throw new InvalidOperationException(
                    "This role is already assigned to this tenant user.");
            }

            entity.TenantUserId = dto.TenantUserId;
            entity.TenantRoleId = dto.TenantRoleId;

            if (dto.IsActive.HasValue)
            {
                entity.IsActive = dto.IsActive.Value;
            }

            entity.UpdatedAt = DateTime.UtcNow;
            entity.UpdatedBy = GetCurrentUserId();

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }

        // UPDATE STATUS
        public async Task<bool> UpdateStatusAsync(
            int id,
            bool isActive,
            CancellationToken cancellationToken = default)
        {
            var userId = GetCurrentUserId();

            var affectedRows = await GetTenantUserRoles()
                .Where(x => x.TenantUserRoleId == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.IsActive, isActive)
                    .SetProperty(x => x.UpdatedAt, DateTime.UtcNow)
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

            var affectedRows = await GetTenantUserRoles()
                .Where(x => x.TenantUserRoleId == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.IsDeleted, true)
                    .SetProperty(x => x.IsActive, false)
                    .SetProperty(x => x.UpdatedAt, DateTime.UtcNow)
                    .SetProperty(x => x.UpdatedBy, userId),
                    cancellationToken);

            return affectedRows > 0;
        }

        // GET USER ROLE ASSIGNMENTS BY TENANT ID
        public async Task<List<TenantUser_RolesResponseDto>> GetByTenantIdAsync(
            int tenantId,
            CancellationToken cancellationToken = default)
        {
            EnsureSuperAdmin();

            if (tenantId <= 0)
                throw new ArgumentOutOfRangeException(nameof(tenantId));

            var entities = await _context.TenantUser_Roles
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    !x.IsDeleted)
                .OrderBy(x => x.TenantUserRoleId)
                .ToListAsync(cancellationToken);

            return entities.Select(MapToResponse).ToList();
        }

        // GET CURRENT TENANT USER ROLES
        private IQueryable<TenantUser_Roles> GetTenantUserRoles()
        {
            var tenantId = GetCurrentTenantId();

            return _context.TenantUser_Roles
                .Where(x =>
                    x.TenantId == tenantId &&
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
        private static TenantUser_RolesResponseDto MapToResponse(
            TenantUser_Roles entity)
        {
            return new TenantUser_RolesResponseDto
            {
                TenantUserRoleId = entity.TenantUserRoleId,
                TenantId = entity.TenantId,
                TenantUserId = entity.TenantUserId,
                TenantRoleId = entity.TenantRoleId,
                IsActive = entity.IsActive,
                IsDeleted = entity.IsDeleted,
                CreatedAt = entity.CreatedAt,
                CreatedBy = entity.CreatedBy,
                UpdatedAt = entity.UpdatedAt,
                UpdatedBy = entity.UpdatedBy
            };
        }

        // VALIDATE SUPER ADMIN
        private void EnsureSuperAdmin()
        {
            var user = _httpContextAccessor.HttpContext?.User;

            if (user?.Identity?.IsAuthenticated != true ||
                !user.IsInRole("SuperAdmin"))
            {
                throw new UnauthorizedAccessException(
                    "Only SuperAdmin can manage tenant user role assignments.");
            }
        }
    }
}
