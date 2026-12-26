using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ArthaNiti.Application.DTOs
{
    public class ClientGSTRegistrationUpdateDto
    {
        public int GSTRegistrationId { get; set; }
        public int ClientId { get; set; }

        public string GSTIN { get; set; } = string.Empty;
        public string LegalName { get; set; } = string.Empty;
        public string? TradeName { get; set; }

        public string RegistrationType { get; set; } = string.Empty;
        public DateTime? RegistrationDate { get; set; }

        [StringLength(200)]
        public string? AuthorizedSignatoryName { get; set; }

        [StringLength(10, MinimumLength = 10)]
        public string? AuthorizedSignatoryPAN { get; set; }



        public int StateId { get; set; }

        public bool IsComposition { get; set; }
        public bool IsReverseChargeApplicable { get; set; }

        public string? FilingFrequency { get; set; }

        public bool IsPrimary { get; set; }
        public bool IsActive { get; set; }
        public string Status { get; set; } = "Active";
    }
}
