using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ArthaNiti.Application.DTOs
{
    public class TenantOnboardingCreateDto
    {
        [Required]
        public required OnboardingOrganizationDto Organization { get; set; }

        [Required]
        public required TenantContactCreateDto Contact { get; set; }

        [Required]
        public required OnboardingAdministratorDto Administrator { get; set; }

        [Range(1, int.MaxValue)]
        public int PlanId { get; set; }

        [Required]
        public List<string> ModuleNames { get; set; } = [];
    }

    public class OnboardingOrganizationDto
    {
        [Required, StringLength(200)]
        public string TenantName { get; set; } = string.Empty;

        [StringLength(200)]
        public string? DisplayName { get; set; }

        [StringLength(100)]
        public string? BusinessType { get; set; }

        [Required, StringLength(50)]
        public string TenantCode { get; set; } = string.Empty;

        [Required, StringLength(63)]
        public string Subdomain { get; set; } = string.Empty;
    }

    public class OnboardingAdministratorDto
    {
        [Required, StringLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string RoleCode { get; set; } = string.Empty;
    }
}
