using ArthaNiti.Domain.Enums;

namespace ArthaNiti.Application.DTOs;

public class SubscriptionPlanPriceResponseDto
{
    public int SubscriptionPlanPriceId { get; set; }

    public int SubscriptionPlanId { get; set; }

    public BillingCycle BillingCycle { get; set; }

    public string BillingCycleName { get; set; } = string.Empty;

    public string CurrencyCode { get; set; } = string.Empty;

    public decimal OriginalPrice { get; set; }

    public decimal SellingPrice { get; set; }

    public decimal SetupFee { get; set; }

    public decimal TaxPercentage { get; set; }

    public bool IsTaxInclusive { get; set; }

    public DateTime EffectiveFrom { get; set; }

    public DateTime? EffectiveTo { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? UpdatedBy { get; set; }
}