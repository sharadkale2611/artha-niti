
using System;

namespace ArthaNiti.Application.DTOs
{
    public class FinancialYearResponseDto
    {
        public int FinancialYearId { get; set; }

        public int TenantId { get; set; }

        public string YearName { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }


        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}
