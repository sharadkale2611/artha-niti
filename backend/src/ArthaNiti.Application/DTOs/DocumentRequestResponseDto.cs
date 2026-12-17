namespace ArthaNiti.Application.DTOs
{
    public class DocumentRequestResponseDto
    {
        public long DocumentRequestId { get; set; }

        public int TenantId { get; set; }

        public long? ClientId { get; set; }

        public long ChecklistId { get; set; }

        public DateTime RequestedOn { get; set; }

        public int Status { get; set; }

        public int ReminderCount { get; set; }

        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}
