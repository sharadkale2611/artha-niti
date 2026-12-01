
namespace ArthaNiti.Application.DTOs;

public class SubscriptionPlanUpdateDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public int TrialDays { get; set; } = 0;
    public int GracePeriodDays { get; set; } = 0;

    public int DisplayOrder { get; set; } = 0;

    public bool IsFree { get; set; } = false;
    public bool IsPopular { get; set; } = false;
    public bool IsPublic { get; set; } = true;
    public bool IsDefault { get; set; } = false;
    public bool IsSystemPlan { get; set; } = false;

    public bool IsActive { get; set; } = true;
}
