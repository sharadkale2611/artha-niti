namespace ArthaNiti.Application.DTOs
{
    public class DocumentMovementResponseDto
    {
        public long DocumentMovementId { get; set; }

        public int TenantId { get; set; }

        public long? DocumentId { get; set; }
        public int Direction { get; set; }

        public string PartyName { get; set; } = string.Empty;

        public DateTime MovementDate { get; set; }

        public string Mode { get; set; } = string.Empty;

        public string? Remarks { get; set; }

        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}
