using ArthaNiti.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace ArthaNiti.Application.PaymentAttempts.DTOs;

public class TenantPaymentAttemptsCreateDto
{
    [Required]
    public int InvoiceId { get; set; }

    public int? PaymentId { get; set; }

    [Required]
    [MaxLength(50)]
    public string PaymentGateway { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? GatewayOrderId { get; set; }

    [MaxLength(150)]
    public string? TransactionId { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999999999")]
    public decimal Amount { get; set; }

    public int? PaymentMethod { get; set; }

    public DateTime? AttemptDate { get; set; }

    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

    [MaxLength(100)]
    public string? FailureCode { get; set; }

    [MaxLength(500)]
    public string? FailureMessage { get; set; }

    public DateTime? NextRetryAt { get; set; }

    public bool IsRetryable { get; set; }

    public string? GatewayResponse { get; set; }
}