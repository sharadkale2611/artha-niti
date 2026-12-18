
using System.ComponentModel.DataAnnotations;

namespace ArthaNiti.Application.DTOs
{
    public class DocumentTypeCreateDto
    {
        [Required]
        [StringLength(150)]
        public string TypeName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string TypeCode { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
