
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Domain.Enums;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ArthaNiti.Infrastructure.Services;

public class SubscriptionFeatureService : ISubscriptionFeatureService
{
    private readonly ArthaNitiDbContext _context;
    private readonly ILogger<SubscriptionFeatureService> _logger;

    public SubscriptionFeatureService(
        ArthaNitiDbContext context,
        ILogger<SubscriptionFeatureService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // =========================================================
    // GET ALL
    // =========================================================
    public async Task<IEnumerable<SubscriptionFeatureResponseDto>> GetAllAsync()
    {
        var features = await _context.SubscriptionFeatures
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.SubscriptionFeatureId)
            .ToListAsync();

        return features.Select(MapToResponse);
    }

    // =========================================================
    // GET BY ID
    // =========================================================
    public async Task<SubscriptionFeatureResponseDto?> GetByIdAsync(int id)
    {
        var feature = await _context.SubscriptionFeatures
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.SubscriptionFeatureId == id &&
                !x.IsDeleted);

        return feature == null ? null : MapToResponse(feature);
    }

    // =========================================================
    // CREATE
    // =========================================================
    public async Task<SubscriptionFeatureResponseDto> CreateAsync(
        SubscriptionFeatureCreateDto dto,
        string? createdBy)
    {
        var code = dto.Code.Trim().ToUpperInvariant();
        var name = dto.Name.Trim();
        var moduleCode = dto.ModuleCode.Trim().ToUpperInvariant();

        ValidateFeature(
            code,
            name,
            moduleCode,
            dto.FeatureType,
            dto.DefaultValue);

        var codeExists = await _context.SubscriptionFeatures
            .AnyAsync(x => x.Code == code);

        if (codeExists)
        {
            throw new InvalidOperationException(
                $"Subscription feature code '{code}' already exists.");
        }

        var feature = new SubscriptionFeature
        {
            Code = code,
            Name = name,
            Description = dto.Description?.Trim(),

            ModuleCode = moduleCode,
            PluginCode = dto.PluginCode?.Trim().ToUpperInvariant(),

            FeatureType = dto.FeatureType,

            Unit = dto.Unit?.Trim(),
            DefaultValue = dto.DefaultValue?.Trim(),

            DisplayOrder = dto.DisplayOrder,

            IsVisible = dto.IsVisible,
            IsSystemFeature = dto.IsSystemFeature,

            IsActive = true,
            IsDeleted = false,

            CreatedAt = DateTime.Now,
            CreatedBy = createdBy
        };

        _context.SubscriptionFeatures.Add(feature);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Subscription feature {Code} created successfully.",
            feature.Code);

        return MapToResponse(feature);
    }

    // =========================================================
    // UPDATE
    // =========================================================
    public async Task<SubscriptionFeatureResponseDto?> UpdateAsync(
        int id,
        SubscriptionFeatureUpdateDto dto,
        string? updatedBy)
    {
        var feature = await _context.SubscriptionFeatures
            .FirstOrDefaultAsync(x =>
                x.SubscriptionFeatureId == id &&
                !x.IsDeleted);

        if (feature == null)
            return null;

        if (feature.IsSystemFeature)
        {
            throw new InvalidOperationException(
                "System subscription features cannot be modified.");
        }

        var code = dto.Code.Trim().ToUpperInvariant();
        var name = dto.Name.Trim();
        var moduleCode = dto.ModuleCode.Trim().ToUpperInvariant();

        ValidateFeature(
            code,
            name,
            moduleCode,
            dto.FeatureType,
            dto.DefaultValue);

        var codeExists = await _context.SubscriptionFeatures
            .AnyAsync(x =>
                x.Code == code &&
                x.SubscriptionFeatureId != id);

        if (codeExists)
        {
            throw new InvalidOperationException(
                $"Subscription feature code '{code}' already exists.");
        }

        feature.Code = code;
        feature.Name = name;
        feature.Description = dto.Description?.Trim();

        feature.ModuleCode = moduleCode;
        feature.PluginCode = dto.PluginCode?.Trim().ToUpperInvariant();

        feature.FeatureType = dto.FeatureType;

        feature.Unit = dto.Unit?.Trim();
        feature.DefaultValue = dto.DefaultValue?.Trim();

        feature.DisplayOrder = dto.DisplayOrder;

        feature.IsVisible = dto.IsVisible;
        feature.IsActive = dto.IsActive;

        feature.UpdatedAt = DateTime.Now;
        feature.UpdatedBy = updatedBy;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Subscription feature {Id} updated successfully.",
            id);

        return MapToResponse(feature);
    }

    // =========================================================
    // DELETE (SOFT DELETE)
    // =========================================================
    public async Task<bool> DeleteAsync(int id, string? deletedBy)
    {
        var feature = await _context.SubscriptionFeatures
            .FirstOrDefaultAsync(x =>
                x.SubscriptionFeatureId == id &&
                !x.IsDeleted);

        if (feature == null)
            return false;

        if (feature.IsSystemFeature)
        {
            throw new InvalidOperationException(
                "System subscription features cannot be deleted.");
        }

        feature.IsDeleted = true;
        feature.IsActive = false;

        feature.UpdatedAt = DateTime.Now;
        feature.UpdatedBy = deletedBy;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Subscription feature {Id} soft deleted.",
            id);

        return true;
    }

    // =========================================================
    // VALIDATION
    // =========================================================
    private static void ValidateFeature(
        string code,
        string name,
        string moduleCode,
        SubscriptionFeatureType featureType,
        string? defaultValue)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new InvalidOperationException("Feature code is required.");

        if (code.Length > 100)
            throw new InvalidOperationException(
                "Feature code cannot exceed 100 characters.");

        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("Feature name is required.");

        if (name.Length > 150)
            throw new InvalidOperationException(
                "Feature name cannot exceed 150 characters.");

        if (string.IsNullOrWhiteSpace(moduleCode))
            throw new InvalidOperationException("Module code is required.");

        if (moduleCode.Length > 100)
            throw new InvalidOperationException(
                "Module code cannot exceed 100 characters.");

        if (!Enum.IsDefined(typeof(SubscriptionFeatureType), featureType))
            throw new InvalidOperationException(
    "Invalid feature type. Allowed values are 1, 2 and 3.");

        if (featureType == SubscriptionFeatureType.BooleanFeature &&
            !string.IsNullOrWhiteSpace(defaultValue))
        {
            if (!bool.TryParse(defaultValue, out _))
            {
                throw new InvalidOperationException(
                    "Boolean feature DefaultValue must be true or false.");
            }
        }
    }

    // =========================================================
    // MAPPING
    // =========================================================
    private static SubscriptionFeatureResponseDto MapToResponse(
        SubscriptionFeature feature)
    {
        return new SubscriptionFeatureResponseDto
        {
            SubscriptionFeatureId = feature.SubscriptionFeatureId,

            Code = feature.Code,
            Name = feature.Name,
            Description = feature.Description,

            ModuleCode = feature.ModuleCode,
            PluginCode = feature.PluginCode,

            FeatureType = feature.FeatureType,

            Unit = feature.Unit,
            DefaultValue = feature.DefaultValue,

            DisplayOrder = feature.DisplayOrder,

            IsVisible = feature.IsVisible,
            IsSystemFeature = feature.IsSystemFeature,

            IsActive = feature.IsActive,

            CreatedAt = feature.CreatedAt,
            CreatedBy = feature.CreatedBy,

            UpdatedAt = feature.UpdatedAt,
            UpdatedBy = feature.UpdatedBy
        };
    }
}
