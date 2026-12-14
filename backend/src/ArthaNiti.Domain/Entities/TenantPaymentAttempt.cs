using ArthaNiti.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace ArthaNiti.Domain.Entities;

public class TenantPaymentAttempt
{
    [Key]
    public int PaymentAttemptId { get; set; }

    public int TenantId { get; set; }

    public int InvoiceId { get; set; }

    public int? PaymentId { get; set; }

    public int AttemptNumber { get; set; } = 1;

    public string PaymentGateway { get; set; } = string.Empty;

    public string? GatewayOrderId { get; set; }

    public string? TransactionId { get; set; }

    public decimal Amount { get; set; }

    public int? PaymentMethod { get; set; }

    public DateTime AttemptDate { get; set; } = DateTime.Now;

    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

    public string? FailureCode { get; set; }

    public string? FailureMessage { get; set; }

    public DateTime? NextRetryAt { get; set; }

    public bool IsRetryable { get; set; }

    public string? GatewayResponse { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? UpdatedBy { get; set; }
}