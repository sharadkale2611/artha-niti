using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ArthaNiti.Application.DTOs
{
    public class TenantModuleCreateDto
    {
        
        public string ModuleName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}
