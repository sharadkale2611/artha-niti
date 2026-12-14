using ArthaNiti.Domain.Enums;

namespace ArthaNiti.Application.DTOs;

public class TenantSubscriptionResponseDto
{
    public int TenantSubscriptionId { get; set; }

    public int TenantId { get; set; }

    public int SubscriptionPlanId { get; set; }

    public int SubscriptionPlanPriceId { get; set; }

    public string SubscriptionNumber { get; set; } = string.Empty;

    public BillingCycle BillingCycle { get; set; }

    public string BillingCycleName { get; set; } = string.Empty;

    public string CurrencyCode { get; set; } = string.Empty;

    public decimal SubscriptionAmount { get; set; }

    public decimal SetupFee { get; set; }

    public decimal TaxPercentage { get; set; }

    public bool IsTaxInclusive { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public DateTime? CurrentPeriodStart { get; set; }

    public DateTime? CurrentPeriodEnd { get; set; }

    public DateTime? TrialStartDate { get; set; }

    public DateTime? TrialEndDate { get; set; }

    public DateTime? NextBillingDate { get; set; }

    public DateTime? LastRenewedAt { get; set; }

    public DateTime? GracePeriodEndDate { get; set; }

    public DateTime? CancellationRequestedAt { get; set; }

    public DateTime? CancelledAt { get; set; }

    public string? CancellationReason { get; set; }

    public string? PaymentProvider { get; set; }

    public string? ExternalSubscriptionId { get; set; }

    public string? ExternalCustomerId { get; set; }

    public bool AutoRenew { get; set; }

    public bool CancelAtPeriodEnd { get; set; }

    public bool IsCurrent { get; set; }

    public TenantSubscriptionStatus Status { get; set; }

    public string StatusName { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? UpdatedBy { get; set; }
}