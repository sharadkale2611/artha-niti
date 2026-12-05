using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace ArthaNiti.Infrastructure.Services
{
    public class TenantSubscriptionHistoryService : ITenantSubscriptionHistoryService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TenantSubscriptionHistoryService(
            ArthaNitiDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        // GET ALL
        public async Task<List<TenantSubscriptionHistoryResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var entities = await GetTenantSubscriptionHistories()
                .AsNoTracking()
                .OrderByDescending(x => x.TenantSubscriptionHistoryId)
                .ToListAsync(cancellationToken);

            return entities.Select(MapToResponse).ToList();
        }

        // GET BY ID
        public async Task<TenantSubscriptionHistoryResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var entity = await GetTenantSubscriptionHistories()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.TenantSubscriptionHistoryId == id,
                    cancellationToken);

            return entity == null ? null : MapToResponse(entity);
        }

        // CREATE
        public async Task<TenantSubscriptionHistoryResponseDto> CreateAsync(
            TenantSubscriptionHistoryCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var tenantId = GetCurrentTenantId();
            var userId = GetCurrentUserId();
            var currentDate = DateTime.UtcNow;

            var entity = new TenantSubscriptionHistory
            {
                TenantId = tenantId,
                TenantSubscriptionId = dto.TenantSubscriptionId,

                PreviousSubscriptionPlanId = dto.PreviousSubscriptionPlanId,
                NewSubscriptionPlanId = dto.NewSubscriptionPlanId,

                PreviousSubscriptionPlanPriceId = dto.PreviousSubscriptionPlanPriceId,
                NewSubscriptionPlanPriceId = dto.NewSubscriptionPlanPriceId,

                PreviousStatus = dto.PreviousStatus,
                NewStatus = dto.NewStatus,

                PreviousBillingCycle = dto.PreviousBillingCycle,
                NewBillingCycle = dto.NewBillingCycle,

                PreviousAmount = dto.PreviousAmount,
                NewAmount = dto.NewAmount,

                PreviousEndDate = dto.PreviousEndDate,
                NewEndDate = dto.NewEndDate,

                CurrencyCode = dto.CurrencyCode,
                ActionType = dto.ActionType,

                Reason = dto.Reason,
                Remarks = dto.Remarks,

                EffectiveDate = dto.EffectiveDate ?? currentDate,

                IsActive = true,
                IsDeleted = false,

                CreatedAt = currentDate,
                CreatedBy = userId
            };

            _context.Set<TenantSubscriptionHistory>().Add(entity);

            await _context.SaveChangesAsync(cancellationToken);

            return MapToResponse(entity);
        }

        // UPDATE
        public async Task<TenantSubscriptionHistoryResponseDto?> UpdateAsync(
            int id,
            TenantSubscriptionHistoryUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var userId = GetCurrentUserId();
            var updatedAt = DateTime.UtcNow;

            // GET EXISTING RECORD
            var entity = await GetTenantSubscriptionHistories()
                .FirstOrDefaultAsync(
                    x => x.TenantSubscriptionHistoryId == id,
                    cancellationToken);

            if (entity == null)
                return null;

            // UPDATE RECORD
            entity.TenantSubscriptionId = dto.TenantSubscriptionId;

            entity.PreviousSubscriptionPlanId = dto.PreviousSubscriptionPlanId;
            entity.NewSubscriptionPlanId = dto.NewSubscriptionPlanId;

            entity.PreviousSubscriptionPlanPriceId = dto.PreviousSubscriptionPlanPriceId;
            entity.NewSubscriptionPlanPriceId = dto.NewSubscriptionPlanPriceId;

            entity.PreviousStatus = dto.PreviousStatus;
            entity.NewStatus = dto.NewStatus;

            entity.PreviousBillingCycle = dto.PreviousBillingCycle;
            entity.NewBillingCycle = dto.NewBillingCycle;

            entity.PreviousAmount = dto.PreviousAmount;
            entity.NewAmount = dto.NewAmount;

            entity.PreviousEndDate = dto.PreviousEndDate;
            entity.NewEndDate = dto.NewEndDate;

            entity.CurrencyCode = dto.CurrencyCode;
            entity.ActionType = dto.ActionType;

            entity.Reason = dto.Reason;
            entity.Remarks = dto.Remarks;

            if (dto.EffectiveDate.HasValue)
                entity.EffectiveDate = dto.EffectiveDate.Value;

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

            var affectedRows = await GetTenantSubscriptionHistories()
                .Where(x => x.TenantSubscriptionHistoryId == id)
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

            var affectedRows = await GetTenantSubscriptionHistories()
                .Where(x => x.TenantSubscriptionHistoryId == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.IsDeleted, true)
                    .SetProperty(x => x.IsActive, false)
                    .SetProperty(x => x.UpdatedAt, updatedAt)
                    .SetProperty(x => x.UpdatedBy, userId),
                    cancellationToken);

            return affectedRows > 0;
        }

        // GET BY TENANT SUBSCRIPTION ID
        public async Task<List<TenantSubscriptionHistoryResponseDto>>
            GetByTenantSubscriptionAsync(
                int tenantSubscriptionId,
                CancellationToken cancellationToken = default)
        {
            var records = await GetTenantSubscriptionHistories()
                .AsNoTracking()
                .Where(x => x.TenantSubscriptionId == tenantSubscriptionId)
                .OrderByDescending(x => x.EffectiveDate)
                .ToListAsync(cancellationToken);

            return records.Select(MapToResponse).ToList();
        }

        // GET TENANT SUBSCRIPTION HISTORIES
        private IQueryable<TenantSubscriptionHistory>
            GetTenantSubscriptionHistories()
        {
            return _context.Set<TenantSubscriptionHistory>()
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
        private static TenantSubscriptionHistoryResponseDto MapToResponse(
            TenantSubscriptionHistory entity)
        {
            return new TenantSubscriptionHistoryResponseDto
            {
                TenantSubscriptionHistoryId = entity.TenantSubscriptionHistoryId,

                TenantId = entity.TenantId,
                TenantSubscriptionId = entity.TenantSubscriptionId,

                PreviousSubscriptionPlanId = entity.PreviousSubscriptionPlanId,
                NewSubscriptionPlanId = entity.NewSubscriptionPlanId,

                PreviousSubscriptionPlanPriceId = entity.PreviousSubscriptionPlanPriceId,
                NewSubscriptionPlanPriceId = entity.NewSubscriptionPlanPriceId,

                PreviousStatus = entity.PreviousStatus,
                NewStatus = entity.NewStatus,

                PreviousBillingCycle = entity.PreviousBillingCycle,
                NewBillingCycle = entity.NewBillingCycle,

                PreviousAmount = entity.PreviousAmount,
                NewAmount = entity.NewAmount,

                PreviousEndDate = entity.PreviousEndDate,
                NewEndDate = entity.NewEndDate,

                CurrencyCode = entity.CurrencyCode,
                ActionType = entity.ActionType,

                Reason = entity.Reason,
                Remarks = entity.Remarks,

                EffectiveDate = entity.EffectiveDate,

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
