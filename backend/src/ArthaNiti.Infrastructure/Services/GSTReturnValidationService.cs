
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace ArthaNiti.Infrastructure.Services
{
    public class GSTReturnValidationService : IGSTReturnValidationService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<GSTReturnValidationService> _logger;

        public GSTReturnValidationService(
            ArthaNitiDbContext context,
            IHttpContextAccessor httpContextAccessor,
            ILogger<GSTReturnValidationService> logger)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        // GET ALL
        public async Task<List<GSTReturnValidationResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var entities = await GetGSTReturnValidations()
                .AsNoTracking()
                .OrderByDescending(x => x.GSTReturnValidationId)
                .ToListAsync(cancellationToken);

            return entities.Select(MapToResponse).ToList();
        }

        // GET BY ID
        public async Task<GSTReturnValidationResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var entity = await GetGSTReturnValidations()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.GSTReturnValidationId == id,
                    cancellationToken);

            return entity == null ? null : MapToResponse(entity);
        }

        // CREATE
        public async Task<GSTReturnValidationResponseDto> CreateAsync(
            GSTReturnValidationCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var tenantId = GetCurrentTenantId();
            var userId = GetCurrentUserId();
            var now = DateTime.UtcNow;

            if (dto.GSTReturnId <= 0)
                throw new InvalidOperationException(
                    "Valid GST Return Id is required.");

            if (string.IsNullOrWhiteSpace(dto.ErrorMessage))
                throw new InvalidOperationException(
                    "Error message is required.");

            if (string.IsNullOrWhiteSpace(dto.Severity))
                throw new InvalidOperationException(
                    "Severity is required.");

            var entity = new GSTReturnValidation
            {
                TenantId = tenantId,
                GSTReturnId = dto.GSTReturnId,

                ErrorCode = dto.ErrorCode?.Trim(),
                ErrorMessage = dto.ErrorMessage.Trim(),
                Severity = dto.Severity.Trim(),
                SourceReference = dto.SourceReference?.Trim(),

                IsResolved = dto.IsResolved,
                ResolvedBy = dto.IsResolved ? userId : null,
                ResolvedAt = dto.IsResolved ? now : null,

                IsActive = dto.IsActive,
                IsDeleted = false,

                CreatedAt = now,
                CreatedBy = userId
            };

            _context.Set<GSTReturnValidation>().Add(entity);

            await _context.SaveChangesAsync(cancellationToken);

            return MapToResponse(entity);
        }

        // UPDATE
        public async Task<GSTReturnValidationResponseDto?> UpdateAsync(
            int id,
            GSTReturnValidationUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var userId = GetCurrentUserId();
            var now = DateTime.UtcNow;

            var entity = await GetGSTReturnValidations()
                .FirstOrDefaultAsync(
                    x => x.GSTReturnValidationId == id,
                    cancellationToken);

            if (entity == null)
                return null;

            if (dto.GSTReturnId <= 0)
                throw new InvalidOperationException(
                    "Valid GST Return Id is required.");

            if (string.IsNullOrWhiteSpace(dto.ErrorMessage))
                throw new InvalidOperationException(
                    "Error message is required.");

            if (string.IsNullOrWhiteSpace(dto.Severity))
                throw new InvalidOperationException(
                    "Severity is required.");

            entity.GSTReturnId = dto.GSTReturnId;

            entity.ErrorCode = dto.ErrorCode?.Trim();
            entity.ErrorMessage = dto.ErrorMessage.Trim();
            entity.Severity = dto.Severity.Trim();
            entity.SourceReference = dto.SourceReference?.Trim();

            entity.IsResolved = dto.IsResolved;

            if (dto.IsResolved)
            {
                if (!entity.IsResolved || entity.ResolvedAt == null)
                {
                    entity.ResolvedBy = userId;
                    entity.ResolvedAt = now;
                }
            }
            else
            {
                entity.ResolvedBy = null;
                entity.ResolvedAt = null;
            }

            entity.IsActive = dto.IsActive;

            entity.UpdatedAt = now;
            entity.UpdatedBy = userId;

            await _context.SaveChangesAsync(cancellationToken);

            return MapToResponse(entity);
        }

        // DELETE / SOFT DELETE
        public async Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var userId = GetCurrentUserId();
            var now = DateTime.UtcNow;

            var affectedRows = await GetGSTReturnValidations()
                .Where(x => x.GSTReturnValidationId == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.IsDeleted, true)
                    .SetProperty(x => x.IsActive, false)
                    .SetProperty(x => x.UpdatedAt, now)
                    .SetProperty(x => x.UpdatedBy, userId),
                    cancellationToken);

            return affectedRows > 0;
        }

        // GET GST RETURN VALIDATIONS
        private IQueryable<GSTReturnValidation> GetGSTReturnValidations()
        {
            return _context.Set<GSTReturnValidation>()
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
        private static GSTReturnValidationResponseDto MapToResponse(
            GSTReturnValidation entity)
        {
            return new GSTReturnValidationResponseDto
            {
                GSTReturnValidationId = entity.GSTReturnValidationId,

                TenantId = entity.TenantId,
                GSTReturnId = entity.GSTReturnId,

                ErrorCode = entity.ErrorCode,
                ErrorMessage = entity.ErrorMessage,
                Severity = entity.Severity,
                SourceReference = entity.SourceReference,

                IsResolved = entity.IsResolved,
                ResolvedBy = entity.ResolvedBy,
                ResolvedAt = entity.ResolvedAt,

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
