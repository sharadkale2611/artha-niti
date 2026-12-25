using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Application.DTOs
{
    public class GSTReturnResponseDto
    {
        public int GSTReturnId { get; set; }

        public int TenantId { get; set; }

        public int ClientId { get; set; }

        public int GSTRegistrationId { get; set; }

        public int? FinancialYearId { get; set; }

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

        public string ReturnStatus { get; set; } = string.Empty;

        public int VersionNumber { get; set; }

        public string? PreparedBy { get; set; }

        public DateTime? PreparedAt { get; set; }

        public DateTime? SubmittedForReviewAt { get; set; }

        public string? ApprovedBy { get; set; }

        public DateTime? ApprovedAt { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}
