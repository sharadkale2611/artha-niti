using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Application.DTOs
{
    public class TenantModuleResponseDto
    {
        public int ModuleId { get; set; }
        public int TenantId { get; set; }
        public string ModuleName { get; set; } = string.Empty;

        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}
