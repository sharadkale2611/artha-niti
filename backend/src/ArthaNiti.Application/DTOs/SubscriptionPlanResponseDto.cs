
namespace ArthaNiti.Application.DTOs;

public class SubscriptionPlanResponseDto
{
    public int SubscriptionPlanId { get; set; }

    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public int TrialDays { get; set; }
    public int GracePeriodDays { get; set; }
    public int DisplayOrder { get; set; }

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

    public bool IsFree { get; set; }
    public bool IsPopular { get; set; }
    public bool IsPublic { get; set; }
    public bool IsDefault { get; set; }
    public bool IsSystemPlan { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}
