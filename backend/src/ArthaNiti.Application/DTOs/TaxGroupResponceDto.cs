
using System;

namespace ArthaNiti.Application.DTOs
{
    public class TaxGroupResponseDto
    {
        public int TaxGroupId { get; set; }

        public int TenantId { get; set; }

        public string GroupName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime? EffectiveFrom { get; set; }

        public DateTime? EffectiveTo { get; set; }

        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}
