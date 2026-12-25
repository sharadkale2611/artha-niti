using System;

namespace ArthaNiti.Application.DTOs.GSTAttachments
{
    public class GSTAttachmentResponseDto
    {
        public int GSTAttachmentId { get; set; }

        public int TenantId { get; set; }

        public int ClientId { get; set; }

        public string ReferenceType { get; set; } = string.Empty;

        public int ReferenceId { get; set; }

        public string? DocumentType { get; set; }

        public string FileName { get; set; } = string.Empty;

        public string FilePath { get; set; } = string.Empty;

        public long? FileSize { get; set; }

        public string? ContentType { get; set; }

        public string? UploadedBy { get; set; }

        public DateTime UploadedAt { get; set; }

        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}