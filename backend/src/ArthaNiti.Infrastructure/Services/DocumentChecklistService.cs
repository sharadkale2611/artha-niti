using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace ArthaNiti.Infrastructure.Services
{
    public class DocumentChecklistService : IDocumentChecklistService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<DocumentChecklistService> _logger;

        public DocumentChecklistService(
            ArthaNitiDbContext context,
            IHttpContextAccessor httpContextAccessor,
            ILogger<DocumentChecklistService> logger)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        // Get Current TenantId
        private int GetTenantId()
        {
            var tenantId = _httpContextAccessor.HttpContext?
                .User.FindFirst("TenantId")?.Value
                ?? _httpContextAccessor.HttpContext?
                .User.FindFirst("tenantId")?.Value;

            if (!int.TryParse(tenantId, out var id) || id <= 0)
                throw new UnauthorizedAccessException(
                    "Invalid tenant.");

            return id;
        }

        // Get Current UserId
        private string GetUserId()
        {
            var userId = _httpContextAccessor.HttpContext?
                .User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? _httpContextAccessor.HttpContext?
                .User.FindFirst("sub")?.Value;

            if (string.IsNullOrWhiteSpace(userId))
                throw new UnauthorizedAccessException(
                    "Invalid user.");

            return userId;
        }

        // Tenant-wise Query
        private IQueryable<DocumentChecklist> GetQuery()
        {
            var tenantId = GetTenantId();

            return _context.DocumentChecklists
                .Where(x => x.TenantId == tenantId
                         && !x.IsDeleted);
        }

        // Validate Client and Service
        // Temporary validation until Client and Service modules are ready
        private Task ValidateReferencesAsync(
            long? clientId,
            long? serviceId,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            GetTenantId();

            if (clientId.HasValue && clientId.Value <= 0)
                throw new ArgumentException("Invalid ClientId.");

            if (serviceId.HasValue && serviceId.Value <= 0)
                throw new ArgumentException("Invalid ServiceId.");

            return Task.CompletedTask;
        }

        // GET ALL
        public async Task<IEnumerable<DocumentChecklistResponseDto>>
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
                    "Error retrieving document checklists.");
                throw;
            }
        }

        // GET BY ID
        public async Task<DocumentChecklistResponseDto?>
            GetByIdAsync(
                long id,
                CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = await GetQuery()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(
                        x => x.DocumentChecklistId == id,
                        cancellationToken);

                return entity == null
                    ? null
                    : MapToResponse(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving checklist {Id}.", id);
                throw;
            }
        }

        // CREATE
        public async Task<DocumentChecklistResponseDto>
            CreateAsync(
                DocumentChecklistCreateDto dto,
                CancellationToken cancellationToken = default)
        {
            try
            {
                await ValidateReferencesAsync(
                    dto.ClientId,
                    dto.ServiceId,
                    cancellationToken);

                if (string.IsNullOrWhiteSpace(dto.Name))
                    throw new ArgumentException(
                        "Checklist name is required.");

                var entity = new DocumentChecklist
                {
                    TenantId = GetTenantId(),
                    ClientId = dto.ClientId,
                    ServiceId = dto.ServiceId,
                    Name = dto.Name.Trim(),
                    DueDate = dto.DueDate?.Date,
                    IsActive = dto.IsActive,
                    IsDeleted = false,
                    CreatedAt = DateTime.Now,
                    CreatedBy = GetUserId()
                };

                await _context.DocumentChecklists.AddAsync(
                    entity, cancellationToken);

                await _context.SaveChangesAsync(
                    cancellationToken);

                return MapToResponse(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error creating document checklist.");
                throw;
            }
        }

        // UPDATE
        public async Task<DocumentChecklistResponseDto?>
            UpdateAsync(
                long id,
                DocumentChecklistUpdateDto dto,
                CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = await GetQuery()
                    .FirstOrDefaultAsync(
                        x => x.DocumentChecklistId == id,
                        cancellationToken);

                if (entity == null)
                    return null;

                await ValidateReferencesAsync(
                    dto.ClientId,
                    dto.ServiceId,
                    cancellationToken);

                if (string.IsNullOrWhiteSpace(dto.Name))
                    throw new ArgumentException(
                        "Checklist name is required.");

                entity.ClientId = dto.ClientId;
                entity.ServiceId = dto.ServiceId;
                entity.Name = dto.Name.Trim();
                entity.DueDate = dto.DueDate?.Date;
                entity.IsActive = dto.IsActive;
                entity.UpdatedAt = DateTime.Now;
                entity.UpdatedBy = GetUserId();

                await _context.SaveChangesAsync(
                    cancellationToken);

                return MapToResponse(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error updating checklist {Id}.", id);
                throw;
            }
        }

        // SOFT DELETE
        public async Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = await GetQuery()
                    .FirstOrDefaultAsync(
                        x => x.DocumentChecklistId == id,
                        cancellationToken);

                if (entity == null)
                    return false;

                entity.IsDeleted = true;
                entity.IsActive = false;
                entity.UpdatedAt = DateTime.Now;
                entity.UpdatedBy = GetUserId();

                await _context.SaveChangesAsync(
                    cancellationToken);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error deleting checklist {Id}.", id);
                throw;
            }
        }

        // GET BY CLIENT ID
        public async Task<IEnumerable<DocumentChecklistResponseDto>>
            GetByClientIdAsync(
                long clientId,
                CancellationToken cancellationToken = default)
        {
            try
            {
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
                    "Error retrieving checklists for client {ClientId}.",
                    clientId);
                throw;
            }
        }

        // GET BY SERVICE ID
        public async Task<IEnumerable<DocumentChecklistResponseDto>>
            GetByServiceIdAsync(
                long serviceId,
                CancellationToken cancellationToken = default)
        {
            try
            {
                var entities = await GetQuery()
                    .AsNoTracking()
                    .Where(x => x.ServiceId == serviceId)
                    .OrderByDescending(x => x.CreatedAt)
                    .ToListAsync(cancellationToken);

                return entities.Select(MapToResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving checklists for service {ServiceId}.",
                    serviceId);
                throw;
            }
        }

        // Entity to Response DTO
        private static DocumentChecklistResponseDto MapToResponse(
            DocumentChecklist entity)
        {
            return new DocumentChecklistResponseDto
            {
                DocumentChecklistId = entity.DocumentChecklistId,
                TenantId = entity.TenantId,
                ClientId = entity.ClientId,
                ServiceId = entity.ServiceId,
                Name = entity.Name,
                DueDate = entity.DueDate,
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
