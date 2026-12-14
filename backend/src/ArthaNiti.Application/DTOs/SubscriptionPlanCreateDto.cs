
namespace ArthaNiti.Application.DTOs;

public class SubscriptionPlanCreateDto
{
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
}
