using ArthaNiti.Domain.Enums;

namespace ArthaNiti.Domain.Entities;

public class TenantSubscription
{
    public int TenantSubscriptionId { get; set; }

    public int TenantId { get; set; }

    public int SubscriptionPlanId { get; set; }

    public int SubscriptionPlanPriceId { get; set; }

    public string SubscriptionNumber { get; set; } = string.Empty;

    public BillingCycle BillingCycle { get; set; } = BillingCycle.Monthly;

    public string CurrencyCode { get; set; } = "INR";

    public decimal SubscriptionAmount { get; set; }

    public decimal SetupFee { get; set; }

    public decimal TaxPercentage { get; set; }

    public bool IsTaxInclusive { get; set; }

    public DateTime StartDate { get; set; } = DateTime.Now;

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

    public bool IsCurrent { get; set; } = true;

    public TenantSubscriptionStatus Status { get; set; } =
        TenantSubscriptionStatus.PendingPayment;

    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? UpdatedBy { get; set; }
}