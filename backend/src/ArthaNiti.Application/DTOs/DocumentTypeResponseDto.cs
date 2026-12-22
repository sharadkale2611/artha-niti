
using System;

namespace ArthaNiti.Application.DTOs
{
    public class DocumentTypeResponseDto
    {
        public int DocumentTypeId { get; set; }

        public int? TenantId { get; set; }

        public string TypeName { get; set; } = string.Empty;

        public string TypeCode { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}
