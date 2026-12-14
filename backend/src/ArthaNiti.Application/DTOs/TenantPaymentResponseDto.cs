using ArthaNiti.Domain.Enums;

namespace ArthaNiti.Application.Payments.DTOs;

public class TenantPaymentResponseDto
{
    public int PaymentId { get; set; }

    public int TenantId { get; set; }

    public int InvoiceId { get; set; }

    public string PaymentNumber { get; set; } = string.Empty;

    public string? TransactionId { get; set; }

    public string? GatewayOrderId { get; set; }

    public string PaymentGateway { get; set; } = string.Empty;

    public int PaymentMethod { get; set; }

    public DateTime? PaymentDate { get; set; }

    public decimal Amount { get; set; }

    public string CurrencyCode { get; set; } = "INR";

    public PaymentStatus Status { get; set; }

    public string StatusName => Status.ToString();

    public string? GatewayResponse { get; set; }

    public string? ReferenceNumber { get; set; }

    public string? Remarks { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? UpdatedBy { get; set; }
}