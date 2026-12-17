
using System;

namespace ArthaNiti.Application.DTOs
{
    public class DocumentResponseDto
    {
        public long DocumentId { get; set; }

        public int TenantId { get; set; }

        public long DocumentFolderId { get; set; }

        public long ClientId { get; set; }

        public int DocumentTypeId { get; set; }

        public string FileName { get; set; } = string.Empty;

        public string FilePath { get; set; } = string.Empty;

        public string MimeType { get; set; } = string.Empty;

        public int SizeKb { get; set; }

        public int FinancialYearId { get; set; }

        public int Status { get; set; }

        public string UploadedBy { get; set; } = string.Empty;

        public DateTime? DeletedAt { get; set; }

        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}
