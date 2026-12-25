
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArthaNiti.Domain.Entities
{
    public class GSTAttachment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GSTAttachmentId { get; set; }

        public int TenantId { get; set; }

        public int ClientId { get; set; }

        [Required]
        [MaxLength(50)]
        public string ReferenceType { get; set; } = string.Empty;

        public int ReferenceId { get; set; }

        [MaxLength(100)]
        public string? DocumentType { get; set; }

        [Required]
        [MaxLength(250)]
        public string FileName { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string FilePath { get; set; } = string.Empty;

        public long? FileSize { get; set; }

        [MaxLength(100)]
        public string? ContentType { get; set; }

        public string? UploadedBy { get; set; }

        public DateTime UploadedAt { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}
