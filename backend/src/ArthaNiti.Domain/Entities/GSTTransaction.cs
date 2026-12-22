
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArthaNiti.Domain.Entities
{
    public class GSTTransaction
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GSTTransactionId { get; set; }

        public int TenantId { get; set; }

        public int ClientId { get; set; }

        public int GSTRegistrationId { get; set; }

        public int? GSTLocationId { get; set; }

        [Required]
        [Column(TypeName = "varchar(100)")]
        public string TransactionNumber { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "varchar(30)")]
        public string TransactionType { get; set; } = string.Empty;

        [Column(TypeName = "date")]
        public DateTime TransactionDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DueDate { get; set; }

        [Required]
        [Column(TypeName = "varchar(200)")]
        public string PartyName { get; set; } = string.Empty;

        [Column(TypeName = "varchar(15)")]
        public string? PartyGSTIN { get; set; }

        [Column(TypeName = "varchar(150)")]
        public string? PartyEmail { get; set; }

        [Column(TypeName = "varchar(20)")]
        public string? PartyMobile { get; set; }

        [Column(TypeName = "nvarchar(500)")]
        public string? BillingAddress { get; set; }

        [Column(TypeName = "nvarchar(500)")]
        public string? ShippingAddress { get; set; }

        public int? PlaceOfSupplyStateId { get; set; }

        [Column(TypeName = "varchar(30)")]
        public string? SupplyType { get; set; }

        public bool ReverseCharge { get; set; } = false;

        public int? OriginalTransactionId { get; set; }

        [Column(TypeName = "varchar(500)")]
        public string? Reason { get; set; }

        [Column(TypeName = "varchar(12)")]
        public string? EWayBillNumber { get; set; }

        [Column(TypeName = "varchar(64)")]
        public string? EInvoiceIRN { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxableAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal IGSTAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CGSTAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SGSTAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CESSAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal RoundOffAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Column(TypeName = "varchar(30)")]
        public string? ITCEligibility { get; set; }

        [Column(TypeName = "varchar(30)")]
        public string? PaymentStatus { get; set; }

        [Required]
        [Column(TypeName = "varchar(30)")]
        public string TransactionStatus { get; set; } = "Draft";

        [Column(TypeName = "varchar(1000)")]
        public string? Notes { get; set; }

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
