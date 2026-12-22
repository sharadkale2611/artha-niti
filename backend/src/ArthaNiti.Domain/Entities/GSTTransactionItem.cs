
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArthaNiti.Domain.Entities
{
    public class GSTTransactionItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GSTTransactionItemId { get; set; }

        public int TenantId { get; set; }

        public int GSTTransactionId { get; set; }

        public int? TaxGroupId { get; set; }

        [Required]
        [Column(TypeName = "varchar(250)")]
        public string ItemDescription { get; set; } = string.Empty;

        [Column(TypeName = "varchar(20)")]
        public string? HSN_SAC { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal Quantity { get; set; } = 1;

        [Column(TypeName = "varchar(30)")]
        public string? Unit { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Rate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxableValue { get; set; }

        [Column(TypeName = "decimal(8,2)")]
        public decimal GSTRate { get; set; }

        [Column(TypeName = "decimal(8,2)")]
        public decimal IGSTRate { get; set; }

        [Column(TypeName = "decimal(8,2)")]
        public decimal CGSTRate { get; set; }

        [Column(TypeName = "decimal(8,2)")]
        public decimal SGSTRate { get; set; }

        [Column(TypeName = "decimal(8,2)")]
        public decimal CESSRate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal IGSTAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CGSTAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SGSTAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CESSAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsDeleted { get; set; } = false;

        [Column(TypeName = "datetime")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column(TypeName = "varchar(450)")]
        public string? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? UpdatedAt { get; set; }

        [Column(TypeName = "varchar(450)")]
        public string? UpdatedBy { get; set; }
    }
}
