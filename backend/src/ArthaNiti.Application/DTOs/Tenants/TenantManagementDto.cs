
namespace ArthaNiti.Application.DTOs.Tenants;

public class TenantManagementDto
{
    public int TenantId { get; set; }
    public string TenantCode { get; set; } = string.Empty;
    public string TenantName { get; set; } = string.Empty;
    public string? Logo { get; set; }
    public string? Slug { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }

    public int TenantStatus { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }

    public SubscriptionInfoDto? Subscription { get; set; }
    public TenantUsageDto Usage { get; set; } = new();
    public List<TenantPlanFeatureDto> PlanFeatures { get; set; } = new();
}

public class SubscriptionInfoDto
{
    public int TenantSubscriptionId { get; set; }
    public string SubscriptionNumber { get; set; } = string.Empty;

    public int SubscriptionPlanId { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public string PlanCode { get; set; } = string.Empty;

    public string StatusName { get; set; } = string.Empty;
    public int Status { get; set; }

    public string BillingCycleName { get; set; } = string.Empty;
    public decimal SubscriptionAmount { get; set; }
    public decimal OriginalPrice { get; set; }
    public decimal SellingPrice { get; set; }
    public decimal SetupFee { get; set; }
    public decimal TaxPercentage { get; set; }
    public string CurrencyCode { get; set; } = "INR";

    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime? TrialEndDate { get; set; }
    public DateTime? NextBillingDate { get; set; }
    public DateTime? GracePeriodEndDate { get; set; }

    public bool AutoRenew { get; set; }
    public bool IsCurrent { get; set; }
    public bool IsFree { get; set; }

    public int TrialDays { get; set; }
    public int GracePeriodDays { get; set; }
}

public class TenantUsageDto
{
    public int TotalBranches { get; set; }
    public int ActiveBranches { get; set; }
    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
}

public class TenantPlanFeatureDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ModuleCode { get; set; } = string.Empty;
    public int FeatureType { get; set; }

    public bool IsEnabled { get; set; }
    public bool IsUnlimited { get; set; }
    public long? LimitValue { get; set; }
    public string? FeatureValue { get; set; }
    public string? Unit { get; set; }
    public int ResetPeriod { get; set; }
    public string ResetPeriodName { get; set; } = string.Empty;
}
