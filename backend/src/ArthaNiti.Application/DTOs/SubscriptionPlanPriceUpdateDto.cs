using ArthaNiti.Domain.Enums;

namespace ArthaNiti.Application.DTOs;

public class SubscriptionPlanPriceUpdateDto
{
    public BillingCycle BillingCycle { get; set; }

    public string CurrencyCode { get; set; } = "INR";

    public decimal OriginalPrice { get; set; }

    public decimal SellingPrice { get; set; }

    public decimal SetupFee { get; set; }

    public decimal TaxPercentage { get; set; }

    public bool IsTaxInclusive { get; set; }

    public DateTime EffectiveFrom { get; set; }

    public DateTime? EffectiveTo { get; set; }

    public bool IsActive { get; set; }
}