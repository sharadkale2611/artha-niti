
using System;

namespace ArthaNiti.Application.DTOs
{
    public class GSTImportResponseDto
    {
        public int GSTImportId { get; set; }

        public int TenantId { get; set; }

        public int ClientId { get; set; }

        public int GSTRegistrationId { get; set; }

        public string ImportType { get; set; } = string.Empty;

        public string? ReturnPeriod { get; set; }

        public string FileName { get; set; } = string.Empty;

        public string? FilePath { get; set; }

        public string? FileHash { get; set; }

        public DateTime ImportedAt { get; set; }

        public string? ImportedBy { get; set; }

        public int TotalRecords { get; set; }

        public int SuccessRecords { get; set; }

        public int FailedRecords { get; set; }

        public string ImportStatus { get; set; } = string.Empty;

        public string? ErrorMessage { get; set; }

        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}
