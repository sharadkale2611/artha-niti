
namespace ArthaNiti.Domain.Entities
{
    public class Client
    {
        public long Id { get; set; }

        public long TenantId { get; set; }

        public string FileNo { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string ClientType { get; set; } = "Company";

        public string? PAN { get; set; }

        public string? GSTIN { get; set; }

        public string? TAN { get; set; }

        public string? CIN { get; set; }

        public string? Email { get; set; }

        public string? Phone { get; set; }

        public string? Address { get; set; }

        public int? StateId { get; set; }

        public int? CityId { get; set; }

        public long? GroupId { get; set; }

        public long? AssignedTo { get; set; }

        public string? ServiceName { get; set; }

        public string ReturnFrequency { get; set; } = "Monthly";

        public string Status { get; set; } = "Active";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }

        public bool IsDeleted { get; set; } = false;

        public DateTime? DeletedAt { get; set; }

        public string? DeletedBy { get; set; }
    }
}
