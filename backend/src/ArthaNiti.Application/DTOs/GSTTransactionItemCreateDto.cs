
using System.ComponentModel.DataAnnotations;

namespace ArthaNiti.Application.DTOs.GSTTransactions
{
    public class GSTTransactionItemCreateDto
    {
        [Range(1, int.MaxValue)]
        public int? TaxGroupId { get; set; }

        [Required]
        [StringLength(250)]
        public string ItemDescription { get; set; } = string.Empty;

        [StringLength(20)]
        public string? HSN_SAC { get; set; }

        [Range(typeof(decimal), "0.001", "999999999999999.999")]
        public decimal Quantity { get; set; } = 1;

        [StringLength(30)]
        public string? Unit { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999.99")]
        public decimal Rate { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999.99")]
        public decimal DiscountAmount { get; set; }

        [Range(typeof(decimal), "0", "100")]
        public decimal GSTRate { get; set; }

        [Range(typeof(decimal), "0", "999999.99")]
        public decimal CESSRate { get; set; }
    }
}
