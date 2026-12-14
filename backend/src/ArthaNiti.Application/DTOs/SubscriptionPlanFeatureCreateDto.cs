using ArthaNiti.Domain.Enums;

namespace ArthaNiti.Application.DTOs;

public class SubscriptionPlanFeatureCreateDto
{
    public int SubscriptionPlanId { get; set; }

    public int SubscriptionFeatureId { get; set; }

    public bool IsEnabled { get; set; } = true;

    public bool IsUnlimited { get; set; }

    public long? LimitValue { get; set; }

    public string? FeatureValue { get; set; }

    public FeatureResetPeriod ResetPeriod { get; set; } =
        FeatureResetPeriod.None;

    public bool IsActive { get; set; } = true;
}