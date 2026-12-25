
using System;

namespace ArthaNiti.Application.DTOs
{
    public class GSTReturnValidationResponseDto
    {
        public int GSTReturnValidationId { get; set; }

        public int TenantId { get; set; }

        public int GSTReturnId { get; set; }

        public string? ErrorCode { get; set; }

        public string ErrorMessage { get; set; } = string.Empty;

        public string Severity { get; set; } = string.Empty;

        public string? SourceReference { get; set; }

        public bool IsResolved { get; set; }

        public string? ResolvedBy { get; set; }

        public DateTime? ResolvedAt { get; set; }

        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}
