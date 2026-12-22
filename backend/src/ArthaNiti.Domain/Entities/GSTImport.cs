
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArthaNiti.Domain.Entities
{
    public class GSTImport
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GSTImportId { get; set; }

        public int TenantId { get; set; }

        public int ClientId { get; set; }

        public int GSTRegistrationId { get; set; }

        [Required]
        [StringLength(50)]
        public string ImportType { get; set; } = string.Empty;

        [StringLength(20)]
        public string? ReturnPeriod { get; set; }

        [Required]
        [StringLength(250)]
        public string FileName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? FilePath { get; set; }

        [StringLength(250)]
        public string? FileHash { get; set; }

        public DateTime ImportedAt { get; set; } = DateTime.UtcNow;

        [StringLength(450)]
        public string? ImportedBy { get; set; }

        public int TotalRecords { get; set; } = 0;

        public int SuccessRecords { get; set; } = 0;

        public int FailedRecords { get; set; } = 0;

        [Required]
        [StringLength(30)]
        public string ImportStatus { get; set; } = "Pending";

        [StringLength(2000)]
        public string? ErrorMessage { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [StringLength(450)]
        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        [StringLength(450)]
        public string? UpdatedBy { get; set; }
    }
}
