namespace ArthaNiti.Application.DTOs
{
    public class DocumentMovementCreateDto
    {
        public long? DocumentId { get; set; }

        public int Direction { get; set; }

        public string PartyName { get; set; } = string.Empty;

        public DateTime MovementDate { get; set; }

        public string Mode { get; set; } = string.Empty;

        public string? Remarks { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
