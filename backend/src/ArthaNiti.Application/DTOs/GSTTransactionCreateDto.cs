
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ArthaNiti.Application.DTOs.GSTTransactions
{
    public class GSTTransactionCreateDto
    {
        [Range(1, int.MaxValue)]
        public int ClientId { get; set; }

        [Range(1, int.MaxValue)]
        public int GSTRegistrationId { get; set; }

        [Range(1, int.MaxValue)]
        public int? GSTLocationId { get; set; }

        [Required]
        [StringLength(100)]
        public string TransactionNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        [RegularExpression("^(Sales|Purchase|CreditNote|DebitNote)$",
            ErrorMessage = "Invalid transaction type.")]
        public string TransactionType { get; set; } = string.Empty;

        [Required]
        public DateTime? TransactionDate { get; set; }

        public DateTime? DueDate { get; set; }

        [Required]
        [StringLength(200)]
        public string PartyName { get; set; } = string.Empty;

        [StringLength(15, MinimumLength = 15)]
        public string? PartyGSTIN { get; set; }

        [EmailAddress]
        [StringLength(150)]
        public string? PartyEmail { get; set; }

        [StringLength(20)]
        public string? PartyMobile { get; set; }

        [StringLength(500)]
        public string? BillingAddress { get; set; }

        [StringLength(500)]
        public string? ShippingAddress { get; set; }

        [Range(1, int.MaxValue)]
        public int? PlaceOfSupplyStateId { get; set; }

        [StringLength(30)]
        public string? SupplyType { get; set; }

        public bool ReverseCharge { get; set; } = false;

        [Range(1, int.MaxValue)]
        public int? OriginalTransactionId { get; set; }

        [StringLength(500)]
        public string? Reason { get; set; }

        [StringLength(12)]
        [RegularExpression("^[0-9]{12}$",
            ErrorMessage = "E-Way Bill Number must contain 12 digits.")]
        public string? EWayBillNumber { get; set; }

        [StringLength(64)]
        public string? EInvoiceIRN { get; set; }

        [Range(typeof(decimal),
            "-9999999999999999.99",
            "9999999999999999.99")]
        public decimal RoundOffAmount { get; set; }

        [StringLength(30)]
        [RegularExpression("^(Eligible|Ineligible|Partial|NotApplicable)$")]
        public string? ITCEligibility { get; set; }

        [StringLength(30)]
        [RegularExpression("^(Unpaid|PartiallyPaid|Paid)$")]
        public string? PaymentStatus { get; set; }

        [Required]
        [StringLength(30)]
        [RegularExpression("^(Draft|Pending|Completed|Filed|Cancelled)$",
            ErrorMessage = "Invalid transaction status.")]
        public string TransactionStatus { get; set; } = "Draft";

        [StringLength(1000)]
        public string? Notes { get; set; }

        public bool IsActive { get; set; } = true;

        [Required]
        public List<GSTTransactionItemCreateDto> Items { get; set; } = new();
    }
}
