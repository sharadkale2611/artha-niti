
using ArthaNiti.Domain.Enums;

namespace ArthaNiti.Application.DTOs;

public class SubscriptionFeatureResponseDto
{
    public int SubscriptionFeatureId { get; set; }

    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public string ModuleCode { get; set; } = string.Empty;
    public string? PluginCode { get; set; }

    public SubscriptionFeatureType FeatureType { get; set; }

    public string? Unit { get; set; }
    public string? DefaultValue { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsVisible { get; set; }
    public bool IsSystemFeature { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}
