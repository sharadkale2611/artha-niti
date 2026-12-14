using ArthaNiti.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace ArthaNiti.Domain.Entities;

public class TenantPayment
{
    [Key]
    public int PaymentId { get; set; }

    public int TenantId { get; set; }

    public int InvoiceId { get; set; }

    public string PaymentNumber { get; set; } = string.Empty;

    public string? TransactionId { get; set; }

    public string? GatewayOrderId { get; set; }

    public string PaymentGateway { get; set; } = string.Empty;

    public int PaymentMethod { get; set; } = 1;

    public DateTime? PaymentDate { get; set; }

    public decimal Amount { get; set; }

    public string CurrencyCode { get; set; } = "INR";

    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

    public string? GatewayResponse { get; set; }

    public string? ReferenceNumber { get; set; }

    public string? Remarks { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? UpdatedBy { get; set; }
}