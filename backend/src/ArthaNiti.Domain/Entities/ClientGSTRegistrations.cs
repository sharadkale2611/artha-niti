using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ArthaNiti.Domain.Entities
{
    public class ClientGSTRegistration
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] 
        public int GSTRegistrationId { get; set; }

        public int TenantId { get; set; }
        public int ClientId { get; set; }

        public string GSTIN { get; set; } = string.Empty;
        public string LegalName { get; set; } = string.Empty;
        public string? TradeName { get; set; }

        public string RegistrationType { get; set; } = string.Empty;
        public DateTime? RegistrationDate { get; set; }

        public int StateId { get; set; }
        public string? AuthorizedSignatoryName { get; set; }

        public string? AuthorizedSignatoryPAN { get; set; }

        public bool IsComposition { get; set; }
        public bool IsReverseChargeApplicable { get; set; }

        public string? FilingFrequency { get; set; }

        public bool IsPrimary { get; set; }

        public string Status { get; set; } = "Active";

        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
