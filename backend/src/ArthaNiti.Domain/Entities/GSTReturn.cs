namespace ArthaNiti.Domain.Entities
{
    public class GSTReturn
    {
        public long GSTReturnId { get; set; }

        public int TenantId { get; set; }

        public long ClientId { get; set; }

        public long GSTRegistrationId { get; set; }

        public long? FinancialYearId { get; set; }

        public string ReturnType { get; set; } = string.Empty;

        public string ReturnPeriod { get; set; } = string.Empty;

        public DateTime? DueDate { get; set; }

        public int TotalInvoices { get; set; }

        public decimal TaxableValue { get; set; }

        public decimal IGSTAmount { get; set; }

        public decimal CGSTAmount { get; set; }

        public decimal SGSTAmount { get; set; }

        public decimal CESSAmount { get; set; }

        public decimal NetTaxLiability { get; set; }

        // 1 = Draft, 2 = Pending Review,
        // 3 = Approved, 4 = Submitted, 5 = Filed
        public int ReturnStatus { get; set; } = 1;

        public int VersionNumber { get; set; } = 1;

        public string? PreparedBy { get; set; }

        public DateTime? PreparedAt { get; set; }

        public DateTime? SubmittedForReviewAt { get; set; }

        public string? ApprovedBy { get; set; }

        public DateTime? ApprovedAt { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}