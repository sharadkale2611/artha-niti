using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ArthaNiti.Application.DTOs
{
    public class GSTReturnCreateDto
    {
        [Required]
        public int ClientId { get; set; }

        [Required]
        public int GSTRegistrationId { get; set; }

        public int? FinancialYearId { get; set; }

        [Required]
        [StringLength(20)]
        public string ReturnType { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string ReturnPeriod { get; set; } = string.Empty;

        public DateTime? DueDate { get; set; }

        public int TotalInvoices { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal TaxableValue { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal IGSTAmount { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal CGSTAmount { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal SGSTAmount { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal CESSAmount { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal NetTaxLiability { get; set; } = 0;

        [StringLength(30)]
        public string ReturnStatus { get; set; } = "Draft";
    }
}
