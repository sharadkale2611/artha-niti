using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Application.DTOs
{
    public class ClientGSTRegistrationUpdateDto
    {
        public long GSTRegistrationId { get; set; }
        public long ClientId { get; set; }

        public string GSTIN { get; set; } = string.Empty;
        public string LegalName { get; set; } = string.Empty;
        public string? TradeName { get; set; }

        public string RegistrationType { get; set; } = string.Empty;
        public DateTime? RegistrationDate { get; set; }

        public long StateId { get; set; }

        public bool IsComposition { get; set; }
        public bool IsReverseChargeApplicable { get; set; }

        public string? FilingFrequency { get; set; }

        public bool IsPrimary { get; set; }

        public string Status { get; set; } = "Active";
    }
}
