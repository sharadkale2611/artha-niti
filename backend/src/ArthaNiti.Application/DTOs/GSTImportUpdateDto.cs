
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ArthaNiti.Application.DTOs
{
    public class GSTImportUpdateDto
    {
        [Range(1, int.MaxValue)]
        public int ClientId { get; set; }

        [Range(1, int.MaxValue)]
        public int GSTRegistrationId { get; set; }

        [Required]
        [StringLength(50)]
        public string ImportType { get; set; } = string.Empty;

        [StringLength(20)]
        public string? ReturnPeriod { get; set; }

        [Required]
        [StringLength(250)]
        public string FileName { get; set; } = string.Empty;

        // Optional: only when replacing existing file
        public IFormFile? FilePath { get; set; }

        [StringLength(250)]
        public string? FileHash { get; set; }

        public int TotalRecords { get; set; } = 0;

        public int SuccessRecords { get; set; } = 0;

        public int FailedRecords { get; set; } = 0;

        [Required]
        [StringLength(30)]
        public string ImportStatus { get; set; } = "Pending";

        [StringLength(2000)]
        public string? ErrorMessage { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
