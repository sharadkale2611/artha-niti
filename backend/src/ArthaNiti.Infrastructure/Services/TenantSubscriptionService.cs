using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Domain.Enums;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ArthaNiti.Infrastructure.Services;

public class TenantSubscriptionService : ITenantSubscriptionService
{
    private readonly ArthaNitiDbContext _context;
    private readonly ILogger<TenantSubscriptionService> _logger;

    private static readonly string[] AllowedCurrencies =
    {
        "INR", "USD", "EUR", "GBP"
    };

    public TenantSubscriptionService(
        ArthaNitiDbContext context,
        ILogger<TenantSubscriptionService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // =========================================================
    // GET ALL
    // =========================================================
    public async Task<IEnumerable<TenantSubscriptionResponseDto>> GetAllAsync()
    {
        var subscriptions = await _context.TenantSubscriptions
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        return subscriptions.Select(MapToResponse);
    }

    // =========================================================
    // GET BY TENANT ID
    // =========================================================
    public async Task<IEnumerable<TenantSubscriptionResponseDto>> GetByTenantIdAsync(
        int tenantId)
    {
        if (tenantId <= 0)
            throw new InvalidOperationException("Invalid TenantId.");

        var subscriptions = await _context.TenantSubscriptions
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId && !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        return subscriptions.Select(MapToResponse);
    }

    // =========================================================
    // GET BY ID
    // =========================================================
    public async Task<TenantSubscriptionResponseDto?> GetByIdAsync(int id)
    {
        if (id <= 0)
            throw new InvalidOperationException("Invalid TenantSubscriptionId.");

        var subscription = await _context.TenantSubscriptions
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.TenantSubscriptionId == id
                                   && !x.IsDeleted);

        return subscription == null ? null : MapToResponse(subscription);
    }

    // =========================================================
    // CREATE
    // =========================================================
    public async Task<TenantSubscriptionResponseDto> CreateAsync(
        TenantSubscriptionCreateDto dto,
        string? createdBy)
    {
        ValidateSubscription(
            dto.BillingCycle,
            dto.CurrencyCode,
            dto.SubscriptionAmount,
            dto.SetupFee,
            dto.TaxPercentage,
            dto.StartDate,
            dto.EndDate,
            dto.CurrentPeriodStart,
            dto.CurrentPeriodEnd,
            dto.TrialStartDate,
            dto.TrialEndDate,
            dto.Status);

        // Validate Plan
        var planExists = await _context.SubscriptionPlans
            .AnyAsync(x => x.SubscriptionPlanId == dto.SubscriptionPlanId
                         && !x.IsDeleted);

        if (!planExists)
            throw new InvalidOperationException("Subscription plan not found.");

        // Validate Plan Price
        var planPrice = await _context.SubscriptionPlanPrices
            .FirstOrDefaultAsync(x =>
                x.SubscriptionPlanPriceId == dto.SubscriptionPlanPriceId &&
                x.SubscriptionPlanId == dto.SubscriptionPlanId &&
                !x.IsDeleted);

        if (planPrice == null)
            throw new InvalidOperationException(
                "Subscription plan price not found or does not belong to the selected plan.");

        // Validate pricing consistency
        if (planPrice.BillingCycle != dto.BillingCycle)
            throw new InvalidOperationException(
                "Billing cycle does not match the selected plan price.");

        if (!string.Equals(
                planPrice.CurrencyCode,
                dto.CurrencyCode.Trim(),
                StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException(
                "Currency does not match the selected plan price.");

        // Prevent multiple current subscriptions for the same tenant.
        var currentSubscriptionExists = await _context.TenantSubscriptions
            .AnyAsync(x => x.TenantId == dto.TenantId
                         && x.IsCurrent
                         && !x.IsDeleted);

        if (dto.IsCurrent && currentSubscriptionExists)
            throw new InvalidOperationException(
      "Tenant already has a current subscription. End or deactivate the existing subscription first.");

        var subscription = new TenantSubscription
        {
            TenantId = dto.TenantId,
            SubscriptionPlanId = dto.SubscriptionPlanId,
            SubscriptionPlanPriceId = dto.SubscriptionPlanPriceId,

            SubscriptionNumber = GenerateSubscriptionNumber(),

            BillingCycle = dto.BillingCycle,
            CurrencyCode = dto.CurrencyCode.Trim().ToUpperInvariant(),

            SubscriptionAmount = dto.SubscriptionAmount,
            SetupFee = dto.SetupFee,
            TaxPercentage = dto.TaxPercentage,
            IsTaxInclusive = dto.IsTaxInclusive,

            StartDate = dto.StartDate,
            EndDate = dto.EndDate,

            CurrentPeriodStart = dto.CurrentPeriodStart,
            CurrentPeriodEnd = dto.CurrentPeriodEnd,

            TrialStartDate = dto.TrialStartDate,
            TrialEndDate = dto.TrialEndDate,

            NextBillingDate = dto.NextBillingDate,
            GracePeriodEndDate = dto.GracePeriodEndDate,

            CancellationReason = dto.CancellationReason,

            PaymentProvider = dto.PaymentProvider,
            ExternalSubscriptionId = dto.ExternalSubscriptionId,
            ExternalCustomerId = dto.ExternalCustomerId,

            AutoRenew = dto.AutoRenew,
            CancelAtPeriodEnd = dto.CancelAtPeriodEnd,
            IsCurrent = dto.IsCurrent,

            Status = dto.Status,
            IsActive = dto.IsActive,
            IsDeleted = false,

            CreatedAt = DateTime.Now,
            CreatedBy = createdBy
        };

        await _context.TenantSubscriptions.AddAsync(subscription);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Tenant subscription created. SubscriptionId: {SubscriptionId}, TenantId: {TenantId}",
            subscription.TenantSubscriptionId,
            subscription.TenantId);

        return MapToResponse(subscription);
    }

    // =========================================================
    // UPDATE
    // =========================================================
    public async Task<TenantSubscriptionResponseDto> UpdateAsync(
        int id,
        TenantSubscriptionUpdateDto dto,
        string? updatedBy)
    {
        var subscription = await _context.TenantSubscriptions
            .FirstOrDefaultAsync(x => x.TenantSubscriptionId == id
                                   && !x.IsDeleted);

        if (subscription == null)
            throw new InvalidOperationException("Tenant subscription not found.");

        ValidateSubscription(
            dto.BillingCycle,
            dto.CurrencyCode,
            dto.SubscriptionAmount,
            dto.SetupFee,
            dto.TaxPercentage,
            dto.StartDate,
            dto.EndDate,
            dto.CurrentPeriodStart,
            dto.CurrentPeriodEnd,
            dto.TrialStartDate,
            dto.TrialEndDate,
            dto.Status);

        // If this subscription is being made current, check for another current one.
        if (dto.IsCurrent)
        {
            var anotherCurrentExists = await _context.TenantSubscriptions
                .AnyAsync(x => x.TenantId == subscription.TenantId
                             && x.TenantSubscriptionId != id
                             && x.IsCurrent
                             && !x.IsDeleted);

            if (anotherCurrentExists)
                throw new InvalidOperationException(
                    "Another current subscription already exists for this tenant.");
        }

        subscription.BillingCycle = dto.BillingCycle;
        subscription.CurrencyCode = dto.CurrencyCode.Trim().ToUpperInvariant();

        subscription.SubscriptionAmount = dto.SubscriptionAmount;
        subscription.SetupFee = dto.SetupFee;
        subscription.TaxPercentage = dto.TaxPercentage;
        subscription.IsTaxInclusive = dto.IsTaxInclusive;

        subscription.StartDate = dto.StartDate;
        subscription.EndDate = dto.EndDate;

        subscription.CurrentPeriodStart = dto.CurrentPeriodStart;
        subscription.CurrentPeriodEnd = dto.CurrentPeriodEnd;

        subscription.TrialStartDate = dto.TrialStartDate;
        subscription.TrialEndDate = dto.TrialEndDate;

        subscription.NextBillingDate = dto.NextBillingDate;
        subscription.LastRenewedAt = dto.LastRenewedAt;
        subscription.GracePeriodEndDate = dto.GracePeriodEndDate;

        subscription.CancellationRequestedAt = dto.CancellationRequestedAt;
        subscription.CancelledAt = dto.CancelledAt;
        subscription.CancellationReason = dto.CancellationReason;

        subscription.PaymentProvider = dto.PaymentProvider;
        subscription.ExternalSubscriptionId = dto.ExternalSubscriptionId;
        subscription.ExternalCustomerId = dto.ExternalCustomerId;

        subscription.AutoRenew = dto.AutoRenew;
        subscription.CancelAtPeriodEnd = dto.CancelAtPeriodEnd;
        subscription.IsCurrent = dto.IsCurrent;

        subscription.Status = dto.Status;
        subscription.IsActive = dto.IsActive;

        subscription.UpdatedAt = DateTime.Now;
        subscription.UpdatedBy = updatedBy;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Tenant subscription updated. SubscriptionId: {SubscriptionId}",
            id);

        return MapToResponse(subscription);
    }

    // =========================================================
    // DELETE (SOFT DELETE)
    // =========================================================
    public async Task<bool> DeleteAsync(int id, string? deletedBy)
    {
        var subscription = await _context.TenantSubscriptions
            .FirstOrDefaultAsync(x => x.TenantSubscriptionId == id
                                   && !x.IsDeleted);

        if (subscription == null)
            return false;

        subscription.IsDeleted = true;
        subscription.IsActive = false;
        subscription.IsCurrent = false;
        subscription.UpdatedAt = DateTime.Now;
        subscription.UpdatedBy = deletedBy;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Tenant subscription soft deleted. SubscriptionId: {SubscriptionId}",
            id);

        return true;
    }

    // =========================================================
    // VALIDATION
    // =========================================================
    private static void ValidateSubscription(
        BillingCycle billingCycle,
        string currencyCode,
        decimal subscriptionAmount,
        decimal setupFee,
        decimal taxPercentage,
        DateTime startDate,
        DateTime? endDate,
        DateTime? currentPeriodStart,
        DateTime? currentPeriodEnd,
        DateTime? trialStartDate,
        DateTime? trialEndDate,
        TenantSubscriptionStatus status)
    {
        if (!Enum.IsDefined(typeof(BillingCycle), billingCycle))
            throw new InvalidOperationException("Invalid billing cycle.");

        if (!Enum.IsDefined(typeof(TenantSubscriptionStatus), status))
            throw new InvalidOperationException("Invalid subscription status.");

        if (string.IsNullOrWhiteSpace(currencyCode))
            throw new InvalidOperationException("Currency code is required.");

        if (!AllowedCurrencies.Contains(currencyCode.Trim().ToUpperInvariant()))
            throw new InvalidOperationException(
                "Currency must be INR, USD, EUR or GBP.");

        if (subscriptionAmount < 0 || setupFee < 0)
            throw new InvalidOperationException(
                "Subscription amount and setup fee cannot be negative.");

        if (taxPercentage < 0 || taxPercentage > 100)
            throw new InvalidOperationException(
      "Tax percentage must be between 0 and 100.");

        if (endDate.HasValue && endDate.Value < startDate)
            throw new InvalidOperationException(
                "EndDate cannot be earlier than StartDate.");

        if (currentPeriodStart.HasValue && currentPeriodEnd.HasValue
            && currentPeriodEnd.Value < currentPeriodStart.Value)
            throw new InvalidOperationException(
                "CurrentPeriodEnd cannot be earlier than CurrentPeriodStart.");

        if (trialStartDate.HasValue && trialEndDate.HasValue
            && trialEndDate.Value < trialStartDate.Value)
            throw new InvalidOperationException(
                "TrialEndDate cannot be earlier than TrialStartDate.");
    }

    // =========================================================
    // GENERATE SUBSCRIPTION NUMBER
    // =========================================================
    private static string GenerateSubscriptionNumber()
    {
        return $"SUB-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
    }

    // =========================================================
    // MAPPING
    // =========================================================
    private static TenantSubscriptionResponseDto MapToResponse(
        TenantSubscription subscription)
    {
        return new TenantSubscriptionResponseDto
        {
            TenantSubscriptionId = subscription.TenantSubscriptionId,
            TenantId = subscription.TenantId,
            SubscriptionPlanId = subscription.SubscriptionPlanId,
            SubscriptionPlanPriceId = subscription.SubscriptionPlanPriceId,

            SubscriptionNumber = subscription.SubscriptionNumber,

            BillingCycle = subscription.BillingCycle,
            BillingCycleName = subscription.BillingCycle.ToString(),

            CurrencyCode = subscription.CurrencyCode,

            SubscriptionAmount = subscription.SubscriptionAmount,
            SetupFee = subscription.SetupFee,
            TaxPercentage = subscription.TaxPercentage,
            IsTaxInclusive = subscription.IsTaxInclusive,

            StartDate = subscription.StartDate,
            EndDate = subscription.EndDate,

            CurrentPeriodStart = subscription.CurrentPeriodStart,
            CurrentPeriodEnd = subscription.CurrentPeriodEnd,

            TrialStartDate = subscription.TrialStartDate,
            TrialEndDate = subscription.TrialEndDate,

            NextBillingDate = subscription.NextBillingDate,
            LastRenewedAt = subscription.LastRenewedAt,
            GracePeriodEndDate = subscription.GracePeriodEndDate,

            CancellationRequestedAt = subscription.CancellationRequestedAt,
            CancelledAt = subscription.CancelledAt,
            CancellationReason = subscription.CancellationReason,

            PaymentProvider = subscription.PaymentProvider,
            ExternalSubscriptionId = subscription.ExternalSubscriptionId,
            ExternalCustomerId = subscription.ExternalCustomerId,

            AutoRenew = subscription.AutoRenew,
            CancelAtPeriodEnd = subscription.CancelAtPeriodEnd,
            IsCurrent = subscription.IsCurrent,

            Status = subscription.Status,
            StatusName = subscription.Status.ToString(),

            IsActive = subscription.IsActive,
            IsDeleted = subscription.IsDeleted,

            CreatedAt = subscription.CreatedAt,
            CreatedBy = subscription.CreatedBy,
            UpdatedAt = subscription.UpdatedAt,
            UpdatedBy = subscription.UpdatedBy
        };
    }
}