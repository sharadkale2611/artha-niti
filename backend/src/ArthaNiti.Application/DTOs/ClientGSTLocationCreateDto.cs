using System.ComponentModel.DataAnnotations;

namespace ArthaNiti.Application.DTOs.ClientGSTLocations
{
    public class ClientGSTLocationCreateDto
    {
        [Required]
        public int ClientId { get; set; }

        [Required]
        public int GSTRegistrationId { get; set; }

        [Required]
        [StringLength(150)]
        public string LocationName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? LocationCode { get; set; }

        [Required]
        [StringLength(250)]
        public string AddressLine1 { get; set; } = string.Empty;

        [StringLength(250)]
        public string? AddressLine2 { get; set; }

        [Required]
        public int CityId { get; set; }

        [Required]
        public int StateId { get; set; }

        [Required]
        [RegularExpression(@"^[0-9]{6}$",
            ErrorMessage = "Pincode must contain exactly 6 digits.")]
        public string Pincode { get; set; } = string.Empty;

        public bool IsPrimary { get; set; } = false;

        public bool IsActive { get; set; } = true;
    }
}