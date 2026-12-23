
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArthaNiti.Domain.Entities
{
    public class GSTImportLine
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GSTImportLineId { get; set; }

        public int TenantId { get; set; }

        public int GSTImportId { get; set; }

        public string? SupplierGSTIN { get; set; }

        public string? SupplierName { get; set; }

        public string? DocumentNumber { get; set; }

        public DateTime? DocumentDate { get; set; }

        public string? DocumentType { get; set; }

        public decimal TaxableValue { get; set; } = 0;

        public decimal IGSTAmount { get; set; } = 0;

        public decimal CGSTAmount { get; set; } = 0;

        public decimal SGSTAmount { get; set; } = 0;

        public decimal CESSAmount { get; set; } = 0;

        public decimal TotalAmount { get; set; } = 0;

        public string? RawData { get; set; }

        public string? ValidationStatus { get; set; }

        public string? ErrorMessage { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}
