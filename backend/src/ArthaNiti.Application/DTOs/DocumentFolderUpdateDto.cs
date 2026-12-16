
using System.ComponentModel.DataAnnotations;

namespace ArthaNiti.Application.DTOs
{
    public class DocumentFolderUpdateDto
    {
        public long ClientId { get; set; }

        public long? ParentId { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        public bool IsSystem { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
