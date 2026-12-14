
using ArthaNiti.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace ArthaNiti.Domain.Entities;

public class TenantInvoice
{
    [Key]
    public int InvoiceId { get; set; }

    public int TenantId { get; set; }

    public int? SubscriptionId { get; set; }

    public string InvoiceNumber { get; set; } = string.Empty;

    public DateTime BillingPeriodStart { get; set; }

    public DateTime BillingPeriodEnd { get; set; }

    public DateTime InvoiceDate { get; set; }

    public DateTime DueDate { get; set; }

    public decimal SubTotal { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal TaxableAmount { get; set; }

    public decimal CGSTAmount { get; set; }

    public decimal SGSTAmount { get; set; }

    public decimal IGSTAmount { get; set; }

    public decimal TotalTaxAmount { get; set; }

    public decimal GrandTotal { get; set; }

    public decimal PaidAmount { get; set; }

    public decimal BalanceAmount { get; set; }

    public string CurrencyCode { get; set; } = "INR";

    public TenantInvoiceStatus Status { get; set; }
        = TenantInvoiceStatus.Draft;

    public string? Notes { get; set; }

    public string? InvoicePdfUrl { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? UpdatedBy { get; set; }
}
