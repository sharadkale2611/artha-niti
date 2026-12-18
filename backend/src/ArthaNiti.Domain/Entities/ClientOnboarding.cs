
namespace ArthaNiti.Domain.Entities
{
    public class ClientOnboarding
    {
        public long Id { get; set; }

        public long TenantId { get; set; }

        public long ClientId { get; set; }

        public long StageId { get; set; }

        public byte ProgressPercent { get; set; }

        public long? AssignedTo { get; set; }

        public string OnboardingStatus { get; set; } = "InProgress";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }

        public DateTime? CompletedAt { get; set; }

        public DateTime? SignedOffAt { get; set; }

        public string? SignedOffBy { get; set; }

        public bool IsDeleted { get; set; } = false;
    }
}
