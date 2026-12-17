
using System;

namespace ArthaNiti.Application.DTOs
{
    public class DocumentFolderResponseDto
    {
        public long DocumentFolderId { get; set; }

        public int TenantId { get; set; }

        public long ClientId { get; set; }

        public long? ParentId { get; set; }

        public string Name { get; set; } = string.Empty;

        public bool IsSystem { get; set; }

        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}
