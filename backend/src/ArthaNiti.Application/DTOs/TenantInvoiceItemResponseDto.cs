
namespace ArthaNiti.Application.InvoiceItems.DTOs;

public class TenantInvoiceItemResponseDto
{
    public int InvoiceItemId { get; set; }
    public int InvoiceId { get; set; }
    public int TenantId { get; set; }
    public int? SubscriptionPlanId { get; set; }

    public string ItemDescription { get; set; } = string.Empty;

    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Amount { get; set; }

    public int? DiscountType { get; set; }
    public decimal DiscountValue { get; set; }
    public decimal DiscountAmount { get; set; }

    public decimal TaxableAmount { get; set; }
    public decimal TaxRate { get; set; }

    public decimal CGSTAmount { get; set; }
    public decimal SGSTAmount { get; set; }
    public decimal IGSTAmount { get; set; }

    public decimal TotalTaxAmount { get; set; }
    public decimal TotalAmount { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
