using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace ArthaNiti.Application.DTOs.GSTChallan
{
    public class GSTChallanCreateDto
    {
        [Required]
        public int ClientId { get; set; }

        [Required]
        public int GSTRegistrationId { get; set; }

        public int? GSTReturnId { get; set; }

        [MaxLength(100)]
        public string? ChallanNumber { get; set; }

        [MaxLength(30)]
        public string? CPIN { get; set; }

        [MaxLength(30)]
        public string? CIN { get; set; }

        [Required]
        public DateTime ChallanDate { get; set; }

        [MaxLength(20)]
        public string? ReturnPeriod { get; set; }

        [Range(0, double.MaxValue)]
        public decimal IGSTAmount { get; set; }

        [Range(0, double.MaxValue)]
        public decimal CGSTAmount { get; set; }

        [Range(0, double.MaxValue)]
        public decimal SGSTAmount { get; set; }

        [Range(0, double.MaxValue)]
        public decimal CESSAmount { get; set; }

        [Range(0, double.MaxValue)]
        public decimal InterestAmount { get; set; }

        [Range(0, double.MaxValue)]
        public decimal LateFeeAmount { get; set; }

        [Range(0, double.MaxValue)]
        public decimal TotalAmount { get; set; }

        [MaxLength(50)]
        public string? PaymentMode { get; set; }

        [MaxLength(150)]
        public string? PaymentReference { get; set; }

        public DateTime? PaymentDate { get; set; }

        [MaxLength(30)]
        public string PaymentStatus { get; set; } = "Pending";

        [MaxLength(500)]
        public IFormFile? ReceiptFile { get; set; }

        public bool IsActive { get; set; } = true;
    }
}