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
    public class DocumentRequestService : IDocumentRequestService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<DocumentRequestService> _logger;

        public DocumentRequestService(
            ArthaNitiDbContext context,
            IHttpContextAccessor httpContextAccessor,
            ILogger<DocumentRequestService> logger)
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

        private IQueryable<DocumentRequest> GetQuery()
        {
            var tenantId = GetTenantId();

            return _context.DocumentRequests
                .Where(x => x.TenantId == tenantId && !x.IsDeleted);
        }

        private async Task ValidateReferencesAsync(
            long? clientId,
            long checklistId,
            CancellationToken cancellationToken)
        {
            var tenantId = GetTenantId();

            if (clientId.HasValue)
                throw new ArgumentException(
                    "ClientId must be null until client reference validation is available.");

            if (checklistId <= 0)
                throw new ArgumentException("Invalid ChecklistId.");

            var checklistExists = await _context.DocumentChecklists
                .AnyAsync(
                    x => x.DocumentChecklistId == checklistId
                        && x.TenantId == tenantId
                        && !x.IsDeleted,
                    cancellationToken);

            if (!checklistExists)
                throw new ArgumentException(
                    "ChecklistId is invalid for this tenant.");
        }

        private static void ValidateValues(int status, int reminderCount)
        {
            if (status < 1 || status > 3)
                throw new ArgumentException(
                    "Status must be 1 (Sent), 2 (Partial), or 3 (Received).");

            if (reminderCount < 0)
                throw new ArgumentException(
                    "ReminderCount cannot be negative.");
        }

        public async Task<IEnumerable<DocumentRequestResponseDto>> GetAllAsync(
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
                    "Error retrieving document requests.");
                throw;
            }
        }

        public async Task<DocumentRequestResponseDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = await GetQuery()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(
                        x => x.DocumentRequestId == id,
                        cancellationToken);

                return entity == null ? null : MapToResponse(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving document request {Id}.", id);
                throw;
            }
        }

        public async Task<IEnumerable<DocumentRequestResponseDto>>
            GetByClientIdAsync(
                long clientId,
                CancellationToken cancellationToken = default)
        {
            try
            {
                if (clientId <= 0)
                    throw new ArgumentException("Invalid ClientId.");

                var entities = await GetQuery()
                    .AsNoTracking()
                    .Where(x => x.ClientId == clientId)
                    .OrderByDescending(x => x.CreatedAt)
                    .ToListAsync(cancellationToken);

                return entities.Select(MapToResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving requests for client {ClientId}.",
                    clientId);
                throw;
            }
        }

        public async Task<IEnumerable<DocumentRequestResponseDto>>
            GetByChecklistIdAsync(
                long checklistId,
                CancellationToken cancellationToken = default)
        {
            try
            {
                var tenantId = GetTenantId();
                var checklistExists = checklistId > 0
                    && await _context.DocumentChecklists
                        .AnyAsync(
                            x => x.DocumentChecklistId == checklistId
                                && x.TenantId == tenantId
                                && !x.IsDeleted,
                            cancellationToken);

                if (!checklistExists)
                    throw new ArgumentException(
                        "ChecklistId is invalid for this tenant.");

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
                    "Error retrieving requests for checklist {ChecklistId}.",
                    checklistId);
                throw;
            }
        }

        public async Task<DocumentRequestResponseDto> CreateAsync(
            DocumentRequestCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            try
            {
                ValidateValues(dto.Status, dto.ReminderCount);
                await ValidateReferencesAsync(
                    dto.ClientId, dto.ChecklistId, cancellationToken);

                var entity = new DocumentRequest
                {
                    TenantId = GetTenantId(),
                    ClientId = dto.ClientId,
                    ChecklistId = dto.ChecklistId,
                    RequestedOn = dto.RequestedOn.Date,
                    Status = dto.Status,
                    ReminderCount = dto.ReminderCount,
                    IsActive = dto.IsActive,
                    IsDeleted = false,
                    CreatedAt = DateTime.Now,
                    CreatedBy = GetUserId()
                };

                await _context.DocumentRequests.AddAsync(
                    entity, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);

                return MapToResponse(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating document request.");
                throw;
            }
        }

        public async Task<DocumentRequestResponseDto?> UpdateAsync(
            long id,
            DocumentRequestUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = await GetQuery()
                    .FirstOrDefaultAsync(
                        x => x.DocumentRequestId == id,
                        cancellationToken);

                if (entity == null)
                    return null;

                ValidateValues(dto.Status, dto.ReminderCount);
                await ValidateReferencesAsync(
                    dto.ClientId, dto.ChecklistId, cancellationToken);

                entity.ClientId = dto.ClientId;
                entity.ChecklistId = dto.ChecklistId;
                entity.RequestedOn = dto.RequestedOn.Date;
                entity.Status = dto.Status;
                entity.ReminderCount = dto.ReminderCount;
                entity.IsActive = dto.IsActive;
                entity.UpdatedAt = DateTime.Now;
                entity.UpdatedBy = GetUserId();

                await _context.SaveChangesAsync(cancellationToken);

                return MapToResponse(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error updating document request {Id}.", id);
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
                        x => x.DocumentRequestId == id,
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
                    "Error deleting document request {Id}.", id);
                throw;
            }
        }

        private static DocumentRequestResponseDto MapToResponse(
            DocumentRequest entity)
        {
            return new DocumentRequestResponseDto
            {
                DocumentRequestId = entity.DocumentRequestId,
                TenantId = entity.TenantId,
                ClientId = entity.ClientId,
                ChecklistId = entity.ChecklistId,
                RequestedOn = entity.RequestedOn,
                Status = entity.Status,
                ReminderCount = entity.ReminderCount,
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
