using System;

namespace ArthaNiti.Application.DTOs.GSTReturnSections
{
    public class GSTReturnSectionResponseDto
    {
        public int GSTReturnSectionId { get; set; }

        public int TenantId { get; set; }

        public int GSTReturnId { get; set; }

        public string SectionCode { get; set; } = string.Empty;

        public string? SectionName { get; set; }

        public string? SupplyType { get; set; }

        public int TotalRecords { get; set; }

        public decimal TaxableValue { get; set; }

        public decimal IGSTAmount { get; set; }

        public decimal CGSTAmount { get; set; }

        public decimal SGSTAmount { get; set; }

        public decimal CESSAmount { get; set; }

        public string? OtherDetails { get; set; }

        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}