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
    public class DocumentMovementService : IDocumentMovementService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<DocumentMovementService> _logger;

        public DocumentMovementService(
            ArthaNitiDbContext context,
            IHttpContextAccessor httpContextAccessor,
            ILogger<DocumentMovementService> logger)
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

        private IQueryable<DocumentMovement> GetQuery()
        {
            var tenantId = GetTenantId();

            return _context.DocumentMovements
                .Where(x => x.TenantId == tenantId && !x.IsDeleted);
        }

        private static void ValidateDto(
            int direction,
            string partyName,
            DateTime movementDate,
            string mode,
            string? remarks)
        {
            if (direction != 1 && direction != 2)
                throw new ArgumentException(
                    "Direction must be 1 (Inward) or 2 (Outward).");

            if (string.IsNullOrWhiteSpace(partyName))
                throw new ArgumentException("PartyName is required.");

            if (partyName.Trim().Length > 150)
                throw new ArgumentException(
                    "PartyName cannot exceed 150 characters.");

            if (movementDate == default)
                throw new ArgumentException("MovementDate is required.");

            if (string.IsNullOrWhiteSpace(mode))
                throw new ArgumentException("Mode is required.");

            if (mode.Trim().Length > 50)
                throw new ArgumentException(
                    "Mode cannot exceed 50 characters.");

            if (remarks?.Length > 255)
                throw new ArgumentException(
                    "Remarks cannot exceed 255 characters.");
        }

        private async Task ValidateDocumentAsync(
            long documentId,
            CancellationToken cancellationToken)
        {
            var tenantId = GetTenantId();
            if (documentId <= 0 ||
                !await _context.Documents.AnyAsync(
                    x => x.DocumentId == documentId
                        && x.TenantId == tenantId
                        && !x.IsDeleted,
                    cancellationToken))
            {
                throw new ArgumentException(
                    "DocumentId is invalid for this tenant.");
            }
        }

        public async Task<IEnumerable<DocumentMovementResponseDto>>
            GetAllAsync(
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
                _logger.LogError(ex, "Error retrieving document movements.");
                throw;
            }
        }

        public async Task<DocumentMovementResponseDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = await GetQuery()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(
                        x => x.DocumentMovementId == id,
                        cancellationToken);

                return entity == null ? null : MapToResponse(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving document movement {Id}.", id);
                throw;
            }
        }

        public async Task<IEnumerable<DocumentMovementResponseDto>>
            GetByDocumentIdAsync(
                long documentId,
                CancellationToken cancellationToken = default)
        {
            try
            {
                await ValidateDocumentAsync(
                    documentId, cancellationToken);

                var entities = await GetQuery()
                    .AsNoTracking()
                    .Where(x => x.DocumentId == documentId)
                    .OrderByDescending(x => x.CreatedAt)
                    .ToListAsync(cancellationToken);

                return entities.Select(MapToResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving movements for document {DocumentId}.",
                    documentId);
                throw;
            }
        }

        public async Task<DocumentMovementResponseDto> CreateAsync(
            DocumentMovementCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            try
            {
                ValidateDto(
                    dto.Direction,
                    dto.PartyName,
                    dto.MovementDate,
                    dto.Mode,
                    dto.Remarks);
                await ValidateDocumentAsync(
                    dto.DocumentId, cancellationToken);

                var entity = new DocumentMovement
                {
                    TenantId = GetTenantId(),
                    DocumentId = dto.DocumentId,
                    Direction = dto.Direction,
                    PartyName = dto.PartyName.Trim(),
                    MovementDate = dto.MovementDate.Date,
                    Mode = dto.Mode.Trim(),
                    Remarks = dto.Remarks?.Trim(),
                    IsActive = dto.IsActive,
                    IsDeleted = false,
                    CreatedAt = DateTime.Now,
                    CreatedBy = GetUserId()
                };

                await _context.DocumentMovements.AddAsync(
                    entity, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);

                return MapToResponse(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating document movement.");
                throw;
            }
        }

        public async Task<DocumentMovementResponseDto?> UpdateAsync(
            long id,
            DocumentMovementUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = await GetQuery()
                    .FirstOrDefaultAsync(
                        x => x.DocumentMovementId == id,
                        cancellationToken);

                if (entity == null)
                    return null;

                ValidateDto(
                    dto.Direction,
                    dto.PartyName,
                    dto.MovementDate,
                    dto.Mode,
                    dto.Remarks);
                await ValidateDocumentAsync(
                    dto.DocumentId, cancellationToken);

                entity.DocumentId = dto.DocumentId;
                entity.Direction = dto.Direction;
                entity.PartyName = dto.PartyName.Trim();
                entity.MovementDate = dto.MovementDate.Date;
                entity.Mode = dto.Mode.Trim();
                entity.Remarks = dto.Remarks?.Trim();
                entity.IsActive = dto.IsActive;
                entity.UpdatedAt = DateTime.Now;
                entity.UpdatedBy = GetUserId();

                await _context.SaveChangesAsync(cancellationToken);

                return MapToResponse(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error updating document movement {Id}.", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = await GetQuery()
                    .FirstOrDefaultAsync(
                        x => x.DocumentMovementId == id,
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
                    "Error deleting document movement {Id}.", id);
                throw;
            }
        }

        private static DocumentMovementResponseDto MapToResponse(
            DocumentMovement entity)
        {
            return new DocumentMovementResponseDto
            {
                DocumentMovementId = entity.DocumentMovementId,
                TenantId = entity.TenantId,
                DocumentId = entity.DocumentId,
                Direction = entity.Direction,
                PartyName = entity.PartyName,
                MovementDate = entity.MovementDate,
                Mode = entity.Mode,
                Remarks = entity.Remarks,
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
