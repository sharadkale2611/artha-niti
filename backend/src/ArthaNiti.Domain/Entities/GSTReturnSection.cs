
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArthaNiti.Domain.Entities
{
    public class GSTReturnSection
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GSTReturnSectionId { get; set; }

        public int TenantId { get; set; }

        public int GSTReturnId { get; set; }

        public string SectionCode { get; set; } = string.Empty;

        public string? SectionName { get; set; }

        public string? SupplyType { get; set; }

        public int TotalRecords { get; set; } = 0;

        public decimal TaxableValue { get; set; } = 0;

        public decimal IGSTAmount { get; set; } = 0;

        public decimal CGSTAmount { get; set; } = 0;

        public decimal SGSTAmount { get; set; } = 0;

        public decimal CESSAmount { get; set; } = 0;

        public string? OtherDetails { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}
