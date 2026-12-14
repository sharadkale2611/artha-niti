using ArthaNiti.Domain.Enums;

namespace ArthaNiti.Application.DTOs;

public class SubscriptionPlanFeatureUpdateDto
{
    public bool IsEnabled { get; set; }

    public bool IsUnlimited { get; set; }

    public long? LimitValue { get; set; }

    public string? FeatureValue { get; set; }

    public FeatureResetPeriod ResetPeriod { get; set; }

    public bool IsActive { get; set; }
}