
namespace ArthaNiti.Domain.Entities;

public class Branch
{
    public int BranchId { get; set; }

    public int TenantId { get; set; } = 1;

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public int CityId { get; set; }

    public string? Address { get; set; }

    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Logo { get; set; }

    public string BranchType { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? UpdatedBy { get; set; }
}
