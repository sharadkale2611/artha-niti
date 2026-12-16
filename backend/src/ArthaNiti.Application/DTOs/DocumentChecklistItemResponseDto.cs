namespace ArthaNiti.Application.DTOs
{
    public class DocumentChecklistItemResponseDto
    {
        public long DocumentChecklistItemId { get; set; }

        public int TenantId { get; set; }

        public long ChecklistId { get; set; }

        public string Title { get; set; } = string.Empty;

        public bool IsReceived { get; set; }

        public long? DocumentId { get; set; }

        public DateTime? ReceivedOn { get; set; }

        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}
