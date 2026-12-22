
using System;
using System.Collections.Generic;

namespace ArthaNiti.Application.DTOs.GSTTransactions
{
    public class GSTTransactionResponseDto
    {
        public int GSTTransactionId { get; set; }

        public int TenantId { get; set; }

        public int ClientId { get; set; }

        public int GSTRegistrationId { get; set; }

        public int? GSTLocationId { get; set; }

        public string TransactionNumber { get; set; } = string.Empty;

        public string TransactionType { get; set; } = string.Empty;

        public DateTime TransactionDate { get; set; }

        public DateTime? DueDate { get; set; }

        public string PartyName { get; set; } = string.Empty;

        public string? PartyGSTIN { get; set; }

        public string? PartyEmail { get; set; }

        public string? PartyMobile { get; set; }

        public string? BillingAddress { get; set; }

        public string? ShippingAddress { get; set; }

        public int? PlaceOfSupplyStateId { get; set; }

        public string? SupplyType { get; set; }

        public bool ReverseCharge { get; set; }

        public int? OriginalTransactionId { get; set; }

        public string? Reason { get; set; }

        public string? EWayBillNumber { get; set; }

        public string? EInvoiceIRN { get; set; }

        public decimal TaxableAmount { get; set; }

        public decimal IGSTAmount { get; set; }

        public decimal CGSTAmount { get; set; }

        public decimal SGSTAmount { get; set; }

        public decimal CESSAmount { get; set; }

        public decimal DiscountAmount { get; set; }

        public decimal RoundOffAmount { get; set; }

        public decimal TotalAmount { get; set; }

        public string? ITCEligibility { get; set; }

        public string? PaymentStatus { get; set; }

        public string TransactionStatus { get; set; } = string.Empty;

        public string? Notes { get; set; }

        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }

        public List<GSTTransactionItemResponseDto> Items { get; set; } = new();
    }
}
