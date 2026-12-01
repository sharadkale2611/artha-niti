
using ArthaNiti.Domain.Enums;

namespace ArthaNiti.Application.DTOs;

public class SubscriptionFeatureCreateDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public string ModuleCode { get; set; } = string.Empty;
    public string? PluginCode { get; set; }

    public SubscriptionFeatureType FeatureType { get; set; } = SubscriptionFeatureType.BooleanFeature;

    public string? Unit { get; set; }
    public string? DefaultValue { get; set; }

    public int DisplayOrder { get; set; } = 0;

    public bool IsVisible { get; set; } = true;
    public bool IsSystemFeature { get; set; } = false;
}
