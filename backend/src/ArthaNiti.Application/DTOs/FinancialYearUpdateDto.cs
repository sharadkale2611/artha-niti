
using System;
using System.ComponentModel.DataAnnotations;

namespace ArthaNiti.Application.DTOs
{
    public class FinancialYearUpdateDto
    {
        [Required]
        [StringLength(20)]
        public string YearName { get; set; } = string.Empty;

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }


        public bool IsActive { get; set; } = true;
    }
}
