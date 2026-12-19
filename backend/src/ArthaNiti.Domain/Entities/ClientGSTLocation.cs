using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArthaNiti.Domain.Entities
{
    public class ClientGSTLocation
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GSTLocationId { get; set; }

        public int TenantId { get; set; }

        public int ClientId { get; set; }

        public int GSTRegistrationId { get; set; }

        public string LocationName { get; set; } = string.Empty;

        public string? LocationCode { get; set; }

        public string AddressLine1 { get; set; } = string.Empty;

        public string? AddressLine2 { get; set; }

        public int CityId { get; set; }

        public int StateId { get; set; }

        public string Pincode { get; set; } = string.Empty;

        public bool IsPrimary { get; set; } = false;

        public bool IsActive { get; set; } = true;

        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}