using ArthaNiti.Domain.Enums;

namespace ArthaNiti.Application.DTOs;

public class SubscriptionPlanFeatureResponseDto
{
    public int SubscriptionPlanFeatureId { get; set; }

    public int SubscriptionPlanId { get; set; }

    public int SubscriptionFeatureId { get; set; }

    public bool IsEnabled { get; set; }

    public bool IsUnlimited { get; set; }

    public long? LimitValue { get; set; }

    public string? FeatureValue { get; set; }

    public FeatureResetPeriod ResetPeriod { get; set; }

    public string ResetPeriodName { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? UpdatedBy { get; set; }
}