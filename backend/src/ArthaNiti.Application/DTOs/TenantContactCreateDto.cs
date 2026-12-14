using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ArthaNiti.Application.DTOs
{
    public class TenantContactCreateDto
    {
        public string ContactPersonName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string? GSTIN { get; set; }

        public string? PAN { get; set; }

        public string City { get; set; } = string.Empty;

        public string? State { get; set; }

        public string? PinCode { get; set; }

        public string? Address { get; set; }
    }
}
