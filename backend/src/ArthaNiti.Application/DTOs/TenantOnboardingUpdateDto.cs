using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ArthaNiti.Application.DTOs
{
    public class TenantOnboardingUpdateDto
    {
        [Required]
        public required OnboardingOrganizationDto Organization
        {
            get; set;
        }

        [Range(1, int.MaxValue)]
        public int TenantContactId { get; set; }

        [Required]
        public required TenantContactCreateDto Contact
        {
            get; set;
        }

        public OnboardingAdministratorDto? Administrator
        {
            get; set;
        }

        [Range(1, int.MaxValue)]
        public int? PlanId { get; set; }

        [Required]
        public List<string> ModuleNames { get; set; } = [];
    }
}