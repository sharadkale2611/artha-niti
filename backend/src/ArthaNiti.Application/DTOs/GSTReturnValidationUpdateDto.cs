
using System.ComponentModel.DataAnnotations;

namespace ArthaNiti.Application.DTOs
{
    public class GSTReturnValidationUpdateDto
    {
        [Range(1, int.MaxValue)]
        public int GSTReturnId { get; set; }

        [StringLength(50)]
        public string? ErrorCode { get; set; }

        [Required]
        [StringLength(1000)]
        public string ErrorMessage { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Severity { get; set; } = string.Empty;

        [StringLength(200)]
        public string? SourceReference { get; set; }

        public bool IsResolved { get; set; } = false;

        [StringLength(450)]
        public string? ResolvedBy { get; set; }

        public DateTime? ResolvedAt { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
