using ArthaNiti.Domain.Enums;

namespace ArthaNiti.Domain.Entities;

public class SubscriptionPlanFeature
{
    public int SubscriptionPlanFeatureId { get; set; }

    public int SubscriptionPlanId { get; set; }

    public int SubscriptionFeatureId { get; set; }

    public bool IsEnabled { get; set; } = true;

    public bool IsUnlimited { get; set; }

    public long? LimitValue { get; set; }

    public string? FeatureValue { get; set; }

    public FeatureResetPeriod ResetPeriod { get; set; } =
        FeatureResetPeriod.None;

    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? UpdatedBy { get; set; }
}