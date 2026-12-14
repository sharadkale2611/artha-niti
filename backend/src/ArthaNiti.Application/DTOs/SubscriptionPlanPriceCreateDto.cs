using ArthaNiti.Domain.Enums;

namespace ArthaNiti.Application.DTOs;

public class SubscriptionPlanPriceCreateDto
{
    public int SubscriptionPlanId { get; set; }

    public BillingCycle BillingCycle { get; set; } = BillingCycle.Monthly;

    public string CurrencyCode { get; set; } = "INR";

    public decimal OriginalPrice { get; set; }

    public decimal SellingPrice { get; set; }

    public decimal SetupFee { get; set; }

    public decimal TaxPercentage { get; set; }

    public bool IsTaxInclusive { get; set; }

    public DateTime EffectiveFrom { get; set; } = DateTime.Now;

    public DateTime? EffectiveTo { get; set; }

    public bool IsActive { get; set; } = true;
}