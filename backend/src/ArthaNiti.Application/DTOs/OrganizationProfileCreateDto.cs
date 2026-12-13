using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ArthaNiti.Application.DTOs
{
    public class OrganizationProfileCreateDto
    {
        [Required]
        public string TenantName { get; set; } = string.Empty;

        public string? DisplayName { get; set; }
        public string? BusinessType { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }

        public string? ContactPersonName { get; set; }
        public string? ContactEmail { get; set; }
        public string? ContactPhoneNumber { get; set; }

        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PinCode { get; set; }
        public string? GSTIN { get; set; }
        public string? PAN { get; set; }

        public string? DomainName { get; set; }
    }
}
