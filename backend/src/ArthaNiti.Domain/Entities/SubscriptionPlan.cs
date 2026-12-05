
namespace ArthaNiti.Domain.Entities;

public class SubscriptionPlan
{
    public int SubscriptionPlanId { get; set; }

    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public int TrialDays { get; set; } = 0;
    public int GracePeriodDays { get; set; } = 0;

    public int DisplayOrder { get; set; } = 0;

    public decimal MonthlyPrice { get; set; }
    public decimal AnnualPrice { get; set; }
    public string CurrencyCode { get; set; } = "INR";

    public long? MaxUsers { get; set; }
    public bool IsUsersUnlimited { get; set; }
    public long? MaxBranches { get; set; }
    public bool IsBranchesUnlimited { get; set; }
    public decimal? StorageGb { get; set; }
    public bool IsStorageUnlimited { get; set; }
    public int ModulesIncluded { get; set; }

    public bool IsFree { get; set; } = false;
    public bool IsPopular { get; set; } = false;
    public bool IsPublic { get; set; } = true;
    public bool IsDefault { get; set; } = false;
    public bool IsSystemPlan { get; set; } = false;

    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}
