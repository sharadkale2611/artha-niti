using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Application.DTOs
{
    public class TaxGroupDetailResponseDto
    {
        public int TaxGroupDetailId { get; set; }
        public int TaxGroupId { get; set; }
        public string? TaxGroupName { get; set; }
        public int TaxRateId { get; set; }
        public string? TaxName { get; set; }
        public string? TaxComponent { get; set; }
        public string? TaxType { get; set; }
        public decimal Rate { get; set; }
        public int Sequence { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
