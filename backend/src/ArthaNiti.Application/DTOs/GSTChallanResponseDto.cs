using System;

namespace ArthaNiti.Application.DTOs.GSTChallan
{
    public class GSTChallanResponseDto
    {
        public int GSTChallanId { get; set; }

        public int TenantId { get; set; }

        public long Id { get; set; }

        public string? ClientName { get; set; }

        public int GSTRegistrationId { get; set; }

        public string? GSTIN { get; set; }

        public int? GSTReturnId { get; set; }

        public string? ChallanNumber { get; set; }

        public string? CPIN { get; set; }

        public string? CIN { get; set; }

        public DateTime ChallanDate { get; set; }

        public string? ReturnPeriod { get; set; }

        public decimal IGSTAmount { get; set; }

        public decimal CGSTAmount { get; set; }

        public decimal SGSTAmount { get; set; }

        public decimal CESSAmount { get; set; }

        public decimal InterestAmount { get; set; }

        public decimal LateFeeAmount { get; set; }

        public decimal TotalAmount { get; set; }

        public string? PaymentMode { get; set; }

        public string? PaymentReference { get; set; }

        public DateTime? PaymentDate { get; set; }

        public string PaymentStatus { get; set; } = "Pending";

        public string? ReceiptPath { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
    }
}