
using System;

namespace ArthaNiti.Application.DTOs.GSTImportLines
{
    public class GSTImportLineResponseDto
    {
        public int GSTImportLineId { get; set; }

        public int TenantId { get; set; }

        public int GSTImportId { get; set; }

        public string? SupplierGSTIN { get; set; }

        public string? SupplierName { get; set; }

        public string? DocumentNumber { get; set; }

        public DateTime? DocumentDate { get; set; }

        public string? DocumentType { get; set; }

        public decimal TaxableValue { get; set; }

        public decimal IGSTAmount { get; set; }

        public decimal CGSTAmount { get; set; }

        public decimal SGSTAmount { get; set; }

        public decimal CESSAmount { get; set; }

        public decimal TotalAmount { get; set; }

        public string? RawData { get; set; }

        public string? ValidationStatus { get; set; }

        public string? ErrorMessage { get; set; }

        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}
