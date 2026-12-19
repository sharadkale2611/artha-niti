
namespace ArthaNiti.Domain.Entities;

public class TaxRate
{
    public int TaxRateId { get; set; }

    public int TenantId { get; set; }

    public string TaxName { get; set; } = string.Empty;

    public string TaxComponent { get; set; } = string.Empty;

    public string? TaxType { get; set; }

    public decimal Rate { get; set; }

    public DateTime EffectiveFrom { get; set; }

    public DateTime? EffectiveTo { get; set; }

    public string? Description { get; set; }

    public bool IsSystemDefault { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; } = false;

    public DateTime CreatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? UpdatedBy { get; set; }
}
