using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Application.DTOs
{
    public class TenantOnboardingResponseDto
    {
        public int TenantId { get; set; }

        public OnboardingOrganizationDto Organization { get; set; }
            = new();

        public int? TenantContactId { get; set; }

        public TenantContactCreateDto? Contact { get; set; }

        public OnboardingAdministratorDto? Administrator { get; set; }

        public int? PlanId { get; set; }

        public int? SubscriptionPlanPriceId { get; set; }

        public int? TenantSubscriptionId { get; set; }

        public List<string> ModuleNames { get; set; } = [];

        public bool IsActive { get; set; }
    }
}
