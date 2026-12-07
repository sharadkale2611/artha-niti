
using ArthaNiti.Domain.Enums;

namespace ArthaNiti.Application.TenantInvoices.DTOs;

public class TenantInvoiceCreateDto
{
    public int TenantId { get; set; }

    public int? SubscriptionId { get; set; }

    public DateTime BillingPeriodStart { get; set; }

    public DateTime BillingPeriodEnd { get; set; }

    public DateTime DueDate { get; set; }

    public decimal SubTotal { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal CGSTAmount { get; set; }

    public decimal SGSTAmount { get; set; }

    public decimal IGSTAmount { get; set; }

    public decimal PaidAmount { get; set; }

    public string CurrencyCode { get; set; } = "INR";

    public TenantInvoiceStatus Status { get; set; }
        = TenantInvoiceStatus.Pending;

    public string? Notes { get; set; }
}
