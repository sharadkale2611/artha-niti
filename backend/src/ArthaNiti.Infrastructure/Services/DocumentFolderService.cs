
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
    public class DocumentFolderService : IDocumentFolderService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DocumentFolderService(
            ArthaNitiDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        // GET ALL
        public async Task<List<DocumentFolderResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var entities = await GetDocumentFolders()
                .AsNoTracking()
                .OrderBy(x => x.DocumentFolderId)
                .ToListAsync(cancellationToken);

            return entities.Select(MapToResponse).ToList();
        }

        // GET BY ID
        public async Task<DocumentFolderResponseDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken = default)
        {
            var entity = await GetDocumentFolders()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.DocumentFolderId == id,
                    cancellationToken);

            return entity == null ? null : MapToResponse(entity);
        }

        // CREATE
        public async Task<DocumentFolderResponseDto> CreateAsync(
            DocumentFolderCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var tenantId = GetCurrentTenantId();
            var userId = GetCurrentUserId();

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                throw new InvalidOperationException(
                    "Folder name is required.");
            }

            // VALIDATE PARENT FOLDER
            if (dto.ParentId.HasValue)
            {
                var parentExists = await GetDocumentFolders()
                    .AnyAsync(
                        x => x.DocumentFolderId == dto.ParentId.Value &&
                             x.ClientId == dto.ClientId,
                        cancellationToken);

                if (!parentExists)
                {
                    throw new InvalidOperationException(
                        "Parent folder not found for this client.");
                }
            }

            // CHECK DUPLICATE FOLDER NAME
            var duplicate = await GetDocumentFolders()
                .AnyAsync(
                    x => x.ClientId == dto.ClientId &&
                         x.ParentId == dto.ParentId &&
                         x.Name == dto.Name.Trim(),
                    cancellationToken);

            if (duplicate)
            {
                throw new InvalidOperationException(
                    "Folder already exists with this name.");
            }

            var entity = new DocumentFolder
            {
                TenantId = tenantId,
                ClientId = dto.ClientId,
                ParentId = dto.ParentId,

                Name = dto.Name.Trim(),
                IsSystem = dto.IsSystem,

                IsActive = dto.IsActive,
                IsDeleted = false,

                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            };

            _context.Set<DocumentFolder>().Add(entity);

            await _context.SaveChangesAsync(cancellationToken);

            return MapToResponse(entity);
        }

        // UPDATE
        public async Task<DocumentFolderResponseDto?> UpdateAsync(
            long id,
            DocumentFolderUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var userId = GetCurrentUserId();
            var updatedAt = DateTime.UtcNow;

            var entity = await GetDocumentFolders()
                .FirstOrDefaultAsync(
                    x => x.DocumentFolderId == id,
                    cancellationToken);

            if (entity == null)
                return null;

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                throw new InvalidOperationException(
                    "Folder name is required.");
            }

            // VALIDATE PARENT FOLDER
            if (dto.ParentId.HasValue)
            {
                if (dto.ParentId.Value == id)
                {
                    throw new InvalidOperationException(
                        "A folder cannot be its own parent.");
                }

                var parentExists = await GetDocumentFolders()
                    .AnyAsync(
                        x => x.DocumentFolderId == dto.ParentId.Value &&
                             x.ClientId == dto.ClientId,
                        cancellationToken);

                if (!parentExists)
                {
                    throw new InvalidOperationException(
                        "Parent folder not found for this client.");
                }
            }

            // CHECK DUPLICATE FOLDER NAME
            var duplicate = await GetDocumentFolders()
                .AnyAsync(
                    x => x.DocumentFolderId != id &&
                         x.ClientId == dto.ClientId &&
                         x.ParentId == dto.ParentId &&
                         x.Name == dto.Name.Trim(),
                    cancellationToken);

            if (duplicate)
            {
                throw new InvalidOperationException(
                    "Folder already exists with this name.");
            }

            entity.ClientId = dto.ClientId;
            entity.ParentId = dto.ParentId;
            entity.Name = dto.Name.Trim();
            entity.IsSystem = dto.IsSystem;
            entity.IsActive = dto.IsActive;

            entity.UpdatedAt = updatedAt;
            entity.UpdatedBy = userId;

            await _context.SaveChangesAsync(cancellationToken);

            return MapToResponse(entity);
        }

        // UPDATE STATUS
        public async Task<bool> UpdateStatusAsync(
            long id,
            bool isActive,
            CancellationToken cancellationToken = default)
        {
            var userId = GetCurrentUserId();
            var updatedAt = DateTime.UtcNow;

            var affectedRows = await GetDocumentFolders()
                .Where(x => x.DocumentFolderId == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.IsActive, isActive)
                    .SetProperty(x => x.UpdatedAt, updatedAt)
                    .SetProperty(x => x.UpdatedBy, userId),
                    cancellationToken);

            return affectedRows > 0;
        }

        // SOFT DELETE
        public async Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken = default)
        {
            var userId = GetCurrentUserId();
            var updatedAt = DateTime.UtcNow;

            var affectedRows = await GetDocumentFolders()
                .Where(x => x.DocumentFolderId == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.IsDeleted, true)
                    .SetProperty(x => x.IsActive, false)
                    .SetProperty(x => x.UpdatedAt, updatedAt)
                    .SetProperty(x => x.UpdatedBy, userId),
                    cancellationToken);

            return affectedRows > 0;
        }

        // GET BY CLIENT
        public async Task<List<DocumentFolderResponseDto>> GetByClientAsync(
            long clientId,
            CancellationToken cancellationToken = default)
        {
            var entities = await GetDocumentFolders()
                .AsNoTracking()
                .Where(x => x.ClientId == clientId)
                .OrderBy(x => x.DocumentFolderId)
                .ToListAsync(cancellationToken);

            return entities.Select(MapToResponse).ToList();
        }

        // GET DOCUMENT FOLDERS
        private IQueryable<DocumentFolder> GetDocumentFolders()
        {
            return _context.Set<DocumentFolder>()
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
        private static DocumentFolderResponseDto MapToResponse(
            DocumentFolder entity)
        {
            return new DocumentFolderResponseDto
            {
                DocumentFolderId = entity.DocumentFolderId,

                TenantId = entity.TenantId,
                ClientId = entity.ClientId,
                ParentId = entity.ParentId,

                Name = entity.Name,
                IsSystem = entity.IsSystem,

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
