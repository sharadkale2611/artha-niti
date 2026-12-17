
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArthaNiti.Domain.Entities
{
    public class Document
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long DocumentId { get; set; }

        public int TenantId { get; set; }

        public long DocumentFolderId { get; set; }

        public long ClientId { get; set; }

        public int DocumentTypeId { get; set; }

        [Required]
        [StringLength(255)]
        public string FileName { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string FilePath { get; set; } = string.Empty;

        [Required]
        [StringLength(80)]
        public string MimeType { get; set; } = string.Empty;

        public int SizeKb { get; set; }

        public int FinancialYearId { get; set; }

        public int Status { get; set; } = 2;

        [Required]
        [StringLength(450)]
        public string UploadedBy { get; set; } = string.Empty;

        public DateTime? DeletedAt { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [StringLength(450)]
        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        [StringLength(450)]
        public string? UpdatedBy { get; set; }
    }
}
