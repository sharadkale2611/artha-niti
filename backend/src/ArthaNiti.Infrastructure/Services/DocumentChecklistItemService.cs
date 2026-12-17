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
    public class DocumentChecklistItemService
        : IDocumentChecklistItemService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<DocumentChecklistItemService> _logger;

        public DocumentChecklistItemService(
            ArthaNitiDbContext context,
            IHttpContextAccessor httpContextAccessor,
            ILogger<DocumentChecklistItemService> logger)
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

        private IQueryable<DocumentChecklistItem> GetQuery()
        {
            var tenantId = GetTenantId();

            return _context.DocumentChecklistItems
                .Where(x => x.TenantId == tenantId && !x.IsDeleted);
        }

        private async Task ValidateChecklistAsync(
            long checklistId,
            CancellationToken cancellationToken)
        {
            var tenantId = GetTenantId();

            if (checklistId <= 0
                || !await _context.DocumentChecklists
                    .AnyAsync(
                        x => x.DocumentChecklistId == checklistId
                            && x.TenantId == tenantId
                            && !x.IsDeleted,
                        cancellationToken))
            {
                throw new ArgumentException(
                    "ChecklistId is invalid for this tenant.");
            }
        }

        private static void ValidateDto(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title is required.");

            if (title.Trim().Length > 200)
                throw new ArgumentException(
                    "Title cannot exceed 200 characters.");
        }

        private async Task ValidateDocumentAsync(
            long? documentId,
            bool isReceived,
            CancellationToken cancellationToken)
        {
            if (!documentId.HasValue)
                return;

            var tenantId = GetTenantId();
            if (!isReceived)
                throw new ArgumentException(
                    "DocumentId can only be set for a received checklist item.");

            if (documentId.Value <= 0 ||
                !await _context.Documents.AnyAsync(
                    x => x.DocumentId == documentId.Value
                        && x.TenantId == tenantId
                        && !x.IsDeleted,
                    cancellationToken))
            {
                throw new ArgumentException(
                    "DocumentId is invalid for this tenant.");
            }
        }

        public async Task<IEnumerable<DocumentChecklistItemResponseDto>>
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
                _logger.LogError(ex,
                    "Error retrieving document checklist items.");
                throw;
            }
        }

        public async Task<DocumentChecklistItemResponseDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = await GetQuery()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(
                        x => x.DocumentChecklistItemId == id,
                        cancellationToken);

                return entity == null ? null : MapToResponse(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving document checklist item {Id}.", id);
                throw;
            }
        }

        public async Task<IEnumerable<DocumentChecklistItemResponseDto>>
            GetByChecklistIdAsync(
                long checklistId,
                CancellationToken cancellationToken = default)
        {
            try
            {
                await ValidateChecklistAsync(
                    checklistId, cancellationToken);

                var entities = await GetQuery()
                    .AsNoTracking()
                    .Where(x => x.ChecklistId == checklistId)
                    .OrderByDescending(x => x.CreatedAt)
                    .ToListAsync(cancellationToken);

                return entities.Select(MapToResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving items for checklist {ChecklistId}.",
                    checklistId);
                throw;
            }
        }

        public async Task<DocumentChecklistItemResponseDto> CreateAsync(
            DocumentChecklistItemCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            try
            {
                ValidateDto(dto.Title);
                await ValidateDocumentAsync(
                    dto.DocumentId, dto.IsReceived, cancellationToken);
                await ValidateChecklistAsync(
                    dto.ChecklistId, cancellationToken);

                var entity = new DocumentChecklistItem
                {
                    TenantId = GetTenantId(),
                    ChecklistId = dto.ChecklistId,
                    Title = dto.Title.Trim(),
                    IsReceived = dto.IsReceived,
                    DocumentId = dto.DocumentId,
                    ReceivedOn = dto.IsReceived
                        ? dto.ReceivedOn?.Date ?? DateTime.Today
                        : null,
                    IsActive = dto.IsActive,
                    IsDeleted = false,
                    CreatedAt = DateTime.Now,
                    CreatedBy = GetUserId()
                };

                await _context.DocumentChecklistItems.AddAsync(
                    entity, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);

                return MapToResponse(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error creating document checklist item.");
                throw;
            }
        }

        public async Task<DocumentChecklistItemResponseDto?> UpdateAsync(
            long id,
            DocumentChecklistItemUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = await GetQuery()
                    .FirstOrDefaultAsync(
                        x => x.DocumentChecklistItemId == id,
                        cancellationToken);

                if (entity == null)
                    return null;

                ValidateDto(dto.Title);
                await ValidateDocumentAsync(
                    dto.DocumentId, dto.IsReceived, cancellationToken);
                await ValidateChecklistAsync(
                    dto.ChecklistId, cancellationToken);

                entity.ChecklistId = dto.ChecklistId;
                entity.Title = dto.Title.Trim();
                entity.IsReceived = dto.IsReceived;
                entity.DocumentId = dto.DocumentId;
                entity.ReceivedOn = dto.IsReceived
                    ? dto.ReceivedOn?.Date ?? DateTime.Today
                    : null;
                entity.IsActive = dto.IsActive;
                entity.UpdatedAt = DateTime.Now;
                entity.UpdatedBy = GetUserId();

                await _context.SaveChangesAsync(cancellationToken);

                return MapToResponse(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error updating document checklist item {Id}.", id);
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
                        x => x.DocumentChecklistItemId == id,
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
                    "Error deleting document checklist item {Id}.", id);
                throw;
            }
        }

        private static DocumentChecklistItemResponseDto MapToResponse(
            DocumentChecklistItem entity)
        {
            return new DocumentChecklistItemResponseDto
            {
                DocumentChecklistItemId = entity.DocumentChecklistItemId,
                TenantId = entity.TenantId,
                ChecklistId = entity.ChecklistId,
                Title = entity.Title,
                IsReceived = entity.IsReceived,
                DocumentId = entity.DocumentId,
                ReceivedOn = entity.ReceivedOn,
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
