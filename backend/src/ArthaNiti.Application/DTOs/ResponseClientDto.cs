using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Application.DTOs
{
    public class ResponseClientDto
    {
        public long Id { get; set; }

        public long TenantId { get; set; }

        public string FileNo { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string ClientType { get; set; } = string.Empty;

        public string? PAN { get; set; }

        public string? GSTIN { get; set; }

        public string? TAN { get; set; }

        public string? CIN { get; set; }

        public string? Email { get; set; }

        public string? Phone { get; set; }

        public string? Address { get; set; }

        public int? StateId { get; set; }

        public int? CityId { get; set; }

        public string? CityName { get; set; }

        public string? StateName { get; set; }

        public long? GroupId { get; set; }

        public string? GroupName { get; set; }

        public long? AssignedTo { get; set; }

        public string? AssignedToName { get; set; }

        public string? ServiceName { get; set; }

        public string ReturnFrequency { get; set; } = "Monthly";

        public string Status { get; set; } = "Active";

        // Onboarding Details
        public long? OnboardingId { get; set; }

        public long? StageId { get; set; }

        public string? CurrentStage { get; set; }

        public int ProgressPercent { get; set; }

        public string OnboardingStatus { get; set; } = "InProgress";

        public DateTime? CompletedAt { get; set; }

        public DateTime? SignedOffAt { get; set; }

        // Audit Details
        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}
