
using System.ComponentModel.DataAnnotations;

namespace ArthaNiti.Application.DTOs.Client
{
    public class ClientCreateDto
    {
        [Required]
        [StringLength(30)]
        public string FileNo { get; set; } = string.Empty;

        [Required]
        [StringLength(190)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string ClientType { get; set; } = "Company";

        [StringLength(10)]
        public string? PAN { get; set; }

        [StringLength(15)]
        public string? GSTIN { get; set; }

        [StringLength(10)]
        public string? TAN { get; set; }

        [StringLength(21)]
        public string? CIN { get; set; }

        [EmailAddress]
        [StringLength(190)]
        public string? Email { get; set; }

        [StringLength(20)]
        public string? Phone { get; set; }

        public string? Address { get; set; }

        public int? StateId { get; set; }

        public int? CityId { get; set; }

        public long? GroupId { get; set; }

        public long? AssignedTo { get; set; }

        public string? ServiceName { get; set; }

        [Required]
        public string ReturnFrequency { get; set; } = "Monthly";

        public string Status { get; set; } = "Active";

    }
}
