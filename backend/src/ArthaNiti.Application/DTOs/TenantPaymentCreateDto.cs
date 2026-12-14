using ArthaNiti.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ArthaNiti.Application.DTOs
{
    public class TenantPaymentCreateDto
    {
        [Required]
        public int InvoiceId { get; set; }

        [Required]
        [MaxLength(50)]
        public string PaymentNumber { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? TransactionId { get; set; }

        [MaxLength(150)]
        public string? GatewayOrderId { get; set; }

        [Required]
        [MaxLength(50)]
        public string PaymentGateway { get; set; } = string.Empty;

        public int PaymentMethod { get; set; } = 1;

        public DateTime? PaymentDate { get; set; }

        [Range(typeof(decimal), "0.01", "9999999999999999")]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(3, MinimumLength = 3)]
        public string CurrencyCode { get; set; } = "INR";

        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

        public string? GatewayResponse { get; set; }

        [MaxLength(100)]
        public string? ReferenceNumber { get; set; }

        [MaxLength(500)]
        public string? Remarks { get; set; }
    }
}
