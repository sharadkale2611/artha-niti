namespace ArthaNiti.Application.DTOs
{
    public class DocumentChecklistItemCreateDto
    {
        public long ChecklistId { get; set; }

        public string Title { get; set; } = string.Empty;

        public bool IsReceived { get; set; }

        public long? DocumentId { get; set; }

        public DateTime? ReceivedOn { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
