
using System;

namespace ArthaNiti.Application.DTOs.GSTTransactions
{
    public class GSTTransactionItemResponseDto
    {
        public int GSTTransactionItemId { get; set; }

        public int TenantId { get; set; }

        public int GSTTransactionId { get; set; }

        public int? TaxGroupId { get; set; }

        public string ItemDescription { get; set; } = string.Empty;

        public string? HSN_SAC { get; set; }

        public decimal Quantity { get; set; }

        public string? Unit { get; set; }

        public decimal Rate { get; set; }

        public decimal DiscountAmount { get; set; }

        public decimal TaxableValue { get; set; }

        public decimal GSTRate { get; set; }

        public decimal IGSTRate { get; set; }

        public decimal CGSTRate { get; set; }

        public decimal SGSTRate { get; set; }

        public decimal CESSRate { get; set; }

        public decimal IGSTAmount { get; set; }

        public decimal CGSTAmount { get; set; }

        public decimal SGSTAmount { get; set; }

        public decimal CESSAmount { get; set; }

        public decimal TotalAmount { get; set; }

        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}
