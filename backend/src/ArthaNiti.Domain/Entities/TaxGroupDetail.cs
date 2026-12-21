
namespace ArthaNiti.Domain.Entities;

public class TaxGroupDetail
{
    public int TaxGroupDetailId { get; set; }
    public int TenantId { get; set; }
    public int TaxGroupId { get; set; }
    public int TaxRateId { get; set; }
    public int Sequence { get; set; } = 1;

    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}
