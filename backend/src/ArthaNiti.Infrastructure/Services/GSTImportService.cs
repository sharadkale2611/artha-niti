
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
    public class GSTImportService : IGSTImportService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GSTImportService(
            ArthaNitiDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        // GET ALL
        public async Task<List<GSTImportResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var entities = await GetGSTImports()
                .AsNoTracking()
                .OrderBy(x => x.GSTImportId)
                .ToListAsync(cancellationToken);

            return entities.Select(MapToResponse).ToList();
        }

        // GET BY ID
        public async Task<GSTImportResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var entity = await GetGSTImports()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.GSTImportId == id,
                    cancellationToken);

            return entity == null ? null : MapToResponse(entity);
        }

        // CREATE
        public async Task<GSTImportResponseDto> CreateAsync(
            GSTImportCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var tenantId = GetCurrentTenantId();
            var userId = GetCurrentUserId();

            if (string.IsNullOrWhiteSpace(dto.ImportType))
            {
                throw new InvalidOperationException(
                    "Import type is required.");
            }

            if (string.IsNullOrWhiteSpace(dto.FileName))
            {
                throw new InvalidOperationException(
                    "File name is required.");
            }

            if (dto.TotalRecords !=
                dto.SuccessRecords + dto.FailedRecords)
            {
                throw new InvalidOperationException(
                    "Total records must equal success records plus failed records.");
            }

            // CHECK DUPLICATE FILE HASH
            if (!string.IsNullOrWhiteSpace(dto.FileHash))
            {
                var duplicate = await GetGSTImports()
                    .AnyAsync(
                        x => x.ClientId == dto.ClientId &&
                             x.FileHash == dto.FileHash,
                        cancellationToken);

                if (duplicate)
                {
                    throw new InvalidOperationException(
                        "This file has already been imported.");
                }
            }

            var entity = new GSTImport
            {
                TenantId = tenantId,
                ClientId = dto.ClientId,
                GSTRegistrationId = dto.GSTRegistrationId,

                ImportType = dto.ImportType.Trim(),
                ReturnPeriod = dto.ReturnPeriod,

                FileName = dto.FileName.Trim(),
                FilePath = dto.FilePath,
                FileHash = dto.FileHash,

                ImportedAt = DateTime.UtcNow,
                ImportedBy = userId,

                TotalRecords = dto.TotalRecords,
                SuccessRecords = dto.SuccessRecords,
                FailedRecords = dto.FailedRecords,

                ImportStatus = dto.ImportStatus,
                ErrorMessage = dto.ErrorMessage,

                IsActive = dto.IsActive,
                IsDeleted = false,

                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            };

            _context.Set<GSTImport>().Add(entity);

            await _context.SaveChangesAsync(cancellationToken);

            return MapToResponse(entity);
        }

        // UPDATE
        public async Task<GSTImportResponseDto?> UpdateAsync(
            int id,
            GSTImportUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var userId = GetCurrentUserId();
            var updatedAt = DateTime.UtcNow;

            var entity = await GetGSTImports()
                .FirstOrDefaultAsync(
                    x => x.GSTImportId == id,
                    cancellationToken);

            if (entity == null)
                return null;

            if (string.IsNullOrWhiteSpace(dto.ImportType))
            {
                throw new InvalidOperationException(
                    "Import type is required.");
            }

            if (string.IsNullOrWhiteSpace(dto.FileName))
            {
                throw new InvalidOperationException(
                    "File name is required.");
            }

            if (dto.TotalRecords !=
                dto.SuccessRecords + dto.FailedRecords)
            {
                throw new InvalidOperationException(
                    "Total records must equal success records plus failed records.");
            }

            // CHECK DUPLICATE FILE HASH
            if (!string.IsNullOrWhiteSpace(dto.FileHash))
            {
                var duplicate = await GetGSTImports()
                    .AnyAsync(
                        x => x.GSTImportId != id &&
                             x.ClientId == dto.ClientId &&
                             x.FileHash == dto.FileHash,
                        cancellationToken);

                if (duplicate)
                {
                    throw new InvalidOperationException(
                        "This file has already been imported.");
                }
            }

            entity.ClientId = dto.ClientId;
            entity.GSTRegistrationId = dto.GSTRegistrationId;

            entity.ImportType = dto.ImportType.Trim();
            entity.ReturnPeriod = dto.ReturnPeriod;

            entity.FileName = dto.FileName.Trim();
            entity.FilePath = dto.FilePath;
            entity.FileHash = dto.FileHash;

            entity.TotalRecords = dto.TotalRecords;
            entity.SuccessRecords = dto.SuccessRecords;
            entity.FailedRecords = dto.FailedRecords;

            entity.ImportStatus = dto.ImportStatus;
            entity.ErrorMessage = dto.ErrorMessage;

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

            var affectedRows = await GetGSTImports()
                .Where(x => x.GSTImportId == id)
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

            var affectedRows = await GetGSTImports()
                .Where(x => x.GSTImportId == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.IsDeleted, true)
                    .SetProperty(x => x.IsActive, false)
                    .SetProperty(x => x.UpdatedAt, updatedAt)
                    .SetProperty(x => x.UpdatedBy, userId),
                    cancellationToken);

            return affectedRows > 0;
        }

        // GET BY CLIENT
        public async Task<List<GSTImportResponseDto>> GetByClientAsync(
            int clientId,
            CancellationToken cancellationToken = default)
        {
            var entities = await GetGSTImports()
                .AsNoTracking()
                .Where(x => x.ClientId == clientId)
                .OrderBy(x => x.GSTImportId)
                .ToListAsync(cancellationToken);

            return entities.Select(MapToResponse).ToList();
        }

        // GET GST IMPORTS
        private IQueryable<GSTImport> GetGSTImports()
        {
            return _context.Set<GSTImport>()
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
        private static GSTImportResponseDto MapToResponse(
            GSTImport entity)
        {
            return new GSTImportResponseDto
            {
                GSTImportId = entity.GSTImportId,

                TenantId = entity.TenantId,
                ClientId = entity.ClientId,
                GSTRegistrationId = entity.GSTRegistrationId,

                ImportType = entity.ImportType,
                ReturnPeriod = entity.ReturnPeriod,

                FileName = entity.FileName,
                FilePath = entity.FilePath,
                FileHash = entity.FileHash,

                ImportedAt = entity.ImportedAt,
                ImportedBy = entity.ImportedBy,

                TotalRecords = entity.TotalRecords,
                SuccessRecords = entity.SuccessRecords,
                FailedRecords = entity.FailedRecords,

                ImportStatus = entity.ImportStatus,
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
