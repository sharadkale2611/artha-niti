using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Domain.Enums;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ArthaNiti.Infrastructure.Services;

public class SubscriptionPlanFeatureService : ISubscriptionPlanFeatureService
{
    private readonly ArthaNitiDbContext _context;
    private readonly ILogger<SubscriptionPlanFeatureService> _logger;

    public SubscriptionPlanFeatureService(
        ArthaNitiDbContext context,
        ILogger<SubscriptionPlanFeatureService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // =========================================================
    // GET ALL
    // =========================================================
    public async Task<IEnumerable<SubscriptionPlanFeatureResponseDto>> GetAllAsync()
    {
        var items = await _context.SubscriptionPlanFeatures
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.SubscriptionPlanId)
            .ThenBy(x => x.SubscriptionFeatureId)
            .ToListAsync();

        return items.Select(MapToResponse);
    }

    // =========================================================
    // GET BY PLAN ID
    // =========================================================
    public async Task<IEnumerable<SubscriptionPlanFeatureResponseDto>> GetByPlanIdAsync(
        int planId)
    {
        if (planId <= 0)
            throw new InvalidOperationException("Invalid SubscriptionPlanId.");

        var planExists = await _context.SubscriptionPlans
            .AnyAsync(x => x.SubscriptionPlanId == planId && !x.IsDeleted);

        if (!planExists)
            throw new InvalidOperationException("Subscription plan not found.");

        var items = await _context.SubscriptionPlanFeatures
            .AsNoTracking()
            .Where(x => x.SubscriptionPlanId == planId && !x.IsDeleted)
            .OrderBy(x => x.SubscriptionFeatureId)
            .ToListAsync();

        return items.Select(MapToResponse);
    }

    // =========================================================
    // GET BY ID
    // =========================================================
    public async Task<SubscriptionPlanFeatureResponseDto?> GetByIdAsync(int id)
    {
        if (id <= 0)
            throw new InvalidOperationException("Invalid SubscriptionPlanFeatureId.");

        var item = await _context.SubscriptionPlanFeatures
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.SubscriptionPlanFeatureId == id
                                   && !x.IsDeleted);

        return item == null ? null : MapToResponse(item);
    }

    // =========================================================
    // CREATE
    // =========================================================
    public async Task<SubscriptionPlanFeatureResponseDto> CreateAsync(
        SubscriptionPlanFeatureCreateDto dto,
        string? createdBy)
    {
        ValidateValues(dto.IsUnlimited, dto.LimitValue, dto.FeatureValue, dto.ResetPeriod);

        // Validate plan
        var planExists = await _context.SubscriptionPlans
            .AnyAsync(x => x.SubscriptionPlanId == dto.SubscriptionPlanId
                         && !x.IsDeleted);

        if (!planExists)
            throw new InvalidOperationException("Subscription plan not found.");

        // Validate feature
        var feature = await _context.SubscriptionFeatures
            .FirstOrDefaultAsync(x => x.SubscriptionFeatureId == dto.SubscriptionFeatureId
                                   && !x.IsDeleted);

        if (feature == null)
            throw new InvalidOperationException("Subscription feature not found.");

        ValidateFeatureType(feature.FeatureType, dto.IsUnlimited, dto.LimitValue);

        // Check existing assignment
        var alreadyAssigned = await _context.SubscriptionPlanFeatures
            .AnyAsync(x => x.SubscriptionPlanId == dto.SubscriptionPlanId
                         && x.SubscriptionFeatureId == dto.SubscriptionFeatureId
                         && !x.IsDeleted);

        if (alreadyAssigned)
            throw new InvalidOperationException(
                "This feature is already assigned to the selected plan.");

        var item = new SubscriptionPlanFeature
        {
            SubscriptionPlanId = dto.SubscriptionPlanId,
            SubscriptionFeatureId = dto.SubscriptionFeatureId,

            IsEnabled = dto.IsEnabled,
            IsUnlimited = dto.IsUnlimited,
            LimitValue = dto.LimitValue,
            FeatureValue = dto.FeatureValue,
            ResetPeriod = dto.ResetPeriod,

            IsActive = dto.IsActive,
            IsDeleted = false,

            CreatedAt = DateTime.Now,
            CreatedBy = createdBy
        };

        await _context.SubscriptionPlanFeatures.AddAsync(item);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Subscription plan feature created. Id: {Id}, PlanId: {PlanId}, FeatureId: {FeatureId}",
            item.SubscriptionPlanFeatureId,
            item.SubscriptionPlanId,
            item.SubscriptionFeatureId);

        return MapToResponse(item);
    }

    // =========================================================
    // UPDATE
    // =========================================================
    public async Task<SubscriptionPlanFeatureResponseDto> UpdateAsync(
        int id,
        SubscriptionPlanFeatureUpdateDto dto,
        string? updatedBy)
    {
        var item = await _context.SubscriptionPlanFeatures
            .FirstOrDefaultAsync(x => x.SubscriptionPlanFeatureId == id
                                   && !x.IsDeleted);

        if (item == null)
            throw new InvalidOperationException("Subscription plan feature not found.");

        ValidateValues(dto.IsUnlimited, dto.LimitValue, dto.FeatureValue, dto.ResetPeriod);

        var feature = await _context.SubscriptionFeatures
            .FirstOrDefaultAsync(x => x.SubscriptionFeatureId == item.SubscriptionFeatureId
                                   && !x.IsDeleted);

        if (feature == null)
            throw new InvalidOperationException("Subscription feature not found.");

        ValidateFeatureType(feature.FeatureType, dto.IsUnlimited, dto.LimitValue);

        item.IsEnabled = dto.IsEnabled;
        item.IsUnlimited = dto.IsUnlimited;
        item.LimitValue = dto.LimitValue;
        item.FeatureValue = dto.FeatureValue;
        item.ResetPeriod = dto.ResetPeriod;
        item.IsActive = dto.IsActive;

        item.UpdatedAt = DateTime.Now;
        item.UpdatedBy = updatedBy;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Subscription plan feature updated. Id: {Id}",
            id);

        return MapToResponse(item);
    }

    // =========================================================
    // DELETE (SOFT DELETE)
    // =========================================================
    public async Task<bool> DeleteAsync(int id, string? deletedBy)
    {
        var item = await _context.SubscriptionPlanFeatures
            .FirstOrDefaultAsync(x => x.SubscriptionPlanFeatureId == id
                                   && !x.IsDeleted);

        if (item == null)
            return false;

        item.IsDeleted = true;
        item.IsActive = false;
        item.UpdatedAt = DateTime.Now;
        item.UpdatedBy = deletedBy;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Subscription plan feature deleted. Id: {Id}",
            id);

        return true;
    }

    // =========================================================
    // VALIDATION
    // =========================================================
    private static void ValidateValues(
        bool isUnlimited,
        long? limitValue,
        string? featureValue,
        FeatureResetPeriod resetPeriod)
    {
        if (!Enum.IsDefined(typeof(FeatureResetPeriod), resetPeriod))
            throw new InvalidOperationException("Invalid ResetPeriod.");

        if (limitValue.HasValue && limitValue.Value < 0)
            throw new InvalidOperationException("LimitValue cannot be negative.");

        if (isUnlimited && limitValue.HasValue)
            throw new InvalidOperationException(
     "LimitValue must be null when IsUnlimited is true.");

        if (featureValue?.Length > 500)
            throw new InvalidOperationException(
                "FeatureValue cannot exceed 500 characters.");
    }

    private static void ValidateFeatureType(
        SubscriptionFeatureType featureType,
        bool isUnlimited,
        long? limitValue)
    {
        if (!Enum.IsDefined(typeof(SubscriptionFeatureType), featureType))
            throw new InvalidOperationException("Invalid FeatureType.");

        if (featureType != SubscriptionFeatureType.NumericLimit
            && (isUnlimited || limitValue.HasValue))
        {
            throw new InvalidOperationException(
                "IsUnlimited and LimitValue can only be used with NumericLimit features.");
        }
    }

    // =========================================================
    // MAPPING
    // =========================================================
    private static SubscriptionPlanFeatureResponseDto MapToResponse(
        SubscriptionPlanFeature item)
    {
        return new SubscriptionPlanFeatureResponseDto
        {
            SubscriptionPlanFeatureId = item.SubscriptionPlanFeatureId,
            SubscriptionPlanId = item.SubscriptionPlanId,
            SubscriptionFeatureId = item.SubscriptionFeatureId,

            IsEnabled = item.IsEnabled,
            IsUnlimited = item.IsUnlimited,
            LimitValue = item.LimitValue,
            FeatureValue = item.FeatureValue,

            ResetPeriod = item.ResetPeriod,
            ResetPeriodName = item.ResetPeriod.ToString(),

            IsActive = item.IsActive,
            IsDeleted = item.IsDeleted,

            CreatedAt = item.CreatedAt,
            CreatedBy = item.CreatedBy,
            UpdatedAt = item.UpdatedAt,
            UpdatedBy = item.UpdatedBy
        };
    }
}