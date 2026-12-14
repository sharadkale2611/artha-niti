using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ArthaNiti.Application.DTOs
{
    public class PlanModuleMappingCreateDto
    {
        [Required]
        public int SubscriptionPlanId { get; set; }

        [Required]
        public int ModuleId { get; set; }

        public bool IsIncluded { get; set; }

        public bool IsActive { get; set; }
    }
}
