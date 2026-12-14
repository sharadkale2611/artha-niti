
using System.ComponentModel.DataAnnotations;

namespace ArthaNiti.Application.InvoiceItems.DTOs;

public class CreateTenantInvoiceItemDto
{
    [Required]
    public int InvoiceId { get; set; }

    [Required]
    public int TenantId { get; set; }

    public int? SubscriptionPlanId { get; set; }

    [Required]
    [MaxLength(250)]
    public string ItemDescription { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "9999999999999999")]
    public decimal Quantity { get; set; } = 1;

    [Range(typeof(decimal), "0", "9999999999999999")]
    public decimal UnitPrice { get; set; }

    public int? DiscountType { get; set; }

    public decimal DiscountValue { get; set; }
    public decimal DiscountAmount { get; set; }

    public decimal TaxRate { get; set; }

    public decimal CGSTAmount { get; set; }
    public decimal SGSTAmount { get; set; }
    public decimal IGSTAmount { get; set; }
}
