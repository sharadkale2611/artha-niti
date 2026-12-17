namespace ArthaNiti.Application.DTOs
{
    public class DocumentRequestCreateDto
    {
        public long? ClientId { get; set; }

        public long ChecklistId { get; set; }

        public DateTime RequestedOn { get; set; } = DateTime.Today;

        public int Status { get; set; } = 1;

        public int ReminderCount { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
