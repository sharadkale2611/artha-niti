using ArthaNiti.Domain.Enums;

namespace ArthaNiti.Application.DTOs;

public class TenantSubscriptionCreateDto
{
    public int TenantId { get; set; }

    public int SubscriptionPlanId { get; set; }

    public int SubscriptionPlanPriceId { get; set; }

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

    public DateTime? GracePeriodEndDate { get; set; }

    public bool AutoRenew { get; set; }

    public bool CancelAtPeriodEnd { get; set; }

    public bool IsCurrent { get; set; } = true;

    public TenantSubscriptionStatus Status { get; set; } =
        TenantSubscriptionStatus.PendingPayment;

    public string? PaymentProvider { get; set; }

    public string? ExternalSubscriptionId { get; set; }

    public string? ExternalCustomerId { get; set; }

    public string? CancellationReason { get; set; }

    public bool IsActive { get; set; } = true;
}