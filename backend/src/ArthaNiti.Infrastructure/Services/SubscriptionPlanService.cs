
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Domain.Enums;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ArthaNiti.Infrastructure.Services;

public class SubscriptionPlanService : ISubscriptionPlanService
{
    private readonly ArthaNitiDbContext _context;
    private readonly ILogger<SubscriptionPlanService> _logger;

    public SubscriptionPlanService(
        ArthaNitiDbContext context,
        ILogger<SubscriptionPlanService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // =========================================================
    // GET ALL
    // =========================================================
    public async Task<IEnumerable<SubscriptionPlanResponseDto>> GetAllAsync()
    {
        var plans = await _context.SubscriptionPlans
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.SubscriptionPlanId)
            .ToListAsync();

        return plans.Select(MapToResponse);
    }

    // =========================================================
    // GET BY ID
    // =========================================================
    public async Task<SubscriptionPlanResponseDto?> GetByIdAsync(int id)
    {
        var plan = await _context.SubscriptionPlans
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.SubscriptionPlanId == id &&
                !x.IsDeleted);

        return plan == null ? null : MapToResponse(plan);
    }

    // =========================================================
    // CREATE
    // =========================================================
    public async Task<SubscriptionPlanResponseDto> CreateAsync(
        SubscriptionPlanCreateDto dto,
        string? createdBy)
    {
        var code = dto.Code.Trim().ToUpperInvariant();
        var name = dto.Name.Trim();

        ValidatePlan(code, name, dto.TrialDays, dto.GracePeriodDays);

        var codeExists = await _context.SubscriptionPlans
            .AnyAsync(x => x.Code == code);

        if (codeExists)
            throw new InvalidOperationException(
                $"Subscription plan code '{code}' already exists.");

        // Only one default plan should exist.
        if (dto.IsDefault)
        {
            var existingDefaults = await _context.SubscriptionPlans
                .Where(x => x.IsDefault && !x.IsDeleted)
                .ToListAsync();

            foreach (var existing in existingDefaults)
            {
                existing.IsDefault = false;
                existing.UpdatedAt = DateTime.Now;
                existing.UpdatedBy = createdBy;
            }
        }

        var plan = new SubscriptionPlan
        {
            Code = code,
            Name = name,
            Description = dto.Description?.Trim(),

            TrialDays = dto.TrialDays,
            GracePeriodDays = dto.GracePeriodDays,
            DisplayOrder = dto.DisplayOrder,

            IsFree = dto.IsFree,
            IsPopular = dto.IsPopular,
            IsPublic = dto.IsPublic,
            IsDefault = dto.IsDefault,
            IsSystemPlan = dto.IsSystemPlan,

            IsActive = true,
            IsDeleted = false,

            CreatedAt = DateTime.Now,
            CreatedBy = createdBy
        };

        _context.SubscriptionPlans.Add(plan);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Subscription plan {Code} created successfully.",
            plan.Code);

        return MapToResponse(plan);
    }

    // =========================================================
    // UPDATE
    // =========================================================
    public async Task<SubscriptionPlanResponseDto?> UpdateAsync(
        int id,
        SubscriptionPlanUpdateDto dto,
        string? updatedBy)
    {
        var plan = await _context.SubscriptionPlans
            .FirstOrDefaultAsync(x =>
                x.SubscriptionPlanId == id &&
                !x.IsDeleted);

        if (plan == null)
            return null;

        var code = dto.Code.Trim().ToUpperInvariant();
        var name = dto.Name.Trim();

        ValidatePlan(code, name, dto.TrialDays, dto.GracePeriodDays);

        var codeExists = await _context.SubscriptionPlans
            .AnyAsync(x =>
                x.Code == code &&
                x.SubscriptionPlanId != id);

        if (codeExists)
            throw new InvalidOperationException(
                $"Subscription plan code '{code}' already exists.");

        // Prevent modifying system plans.
        if (plan.IsSystemPlan)
        {
            throw new InvalidOperationException(
    "System subscription plans cannot be modified.");
        }

        // Only one default plan should exist.
        if (dto.IsDefault)
        {
            var existingDefaults = await _context.SubscriptionPlans
                .Where(x =>
                    x.IsDefault &&
                    !x.IsDeleted &&
                    x.SubscriptionPlanId != id)
                .ToListAsync();

            foreach (var existing in existingDefaults)
            {
                existing.IsDefault = false;
                existing.UpdatedAt = DateTime.Now;
                existing.UpdatedBy = updatedBy;
            }
        }

        plan.Code = code;
        plan.Name = name;
        plan.Description = dto.Description?.Trim();

        plan.TrialDays = dto.TrialDays;
        plan.GracePeriodDays = dto.GracePeriodDays;
        plan.DisplayOrder = dto.DisplayOrder;

        plan.IsFree = dto.IsFree;
        plan.IsPopular = dto.IsPopular;
        plan.IsPublic = dto.IsPublic;
        plan.IsDefault = dto.IsDefault;
        plan.IsActive = dto.IsActive;

        // Keep System Plan flag unchanged during update.
        plan.UpdatedAt = DateTime.Now;
        plan.UpdatedBy = updatedBy;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Subscription plan {Id} updated successfully.",
            id);

        return MapToResponse(plan);
    }

    // =========================================================
    // DELETE (SOFT DELETE)
    // =========================================================
    public async Task<bool> DeleteAsync(int id, string? deletedBy)
    {
        var plan = await _context.SubscriptionPlans
            .FirstOrDefaultAsync(x =>
                x.SubscriptionPlanId == id &&
                !x.IsDeleted);

        if (plan == null)
            return false;

        if (plan.IsSystemPlan)
        {
            throw new InvalidOperationException(
                "System subscription plans cannot be deleted.");
        }

        plan.IsDeleted = true;
        plan.IsActive = false;
        plan.IsDefault = false;
        plan.UpdatedAt = DateTime.Now;
        plan.UpdatedBy = deletedBy;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Subscription plan {Id} soft deleted.",
            id);

        return true;
    }

    // =========================================================
    // VALIDATION
    // =========================================================
    private static void ValidatePlan(
        string code,
        string name,
        int trialDays,
        int gracePeriodDays)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new InvalidOperationException("Plan code is required.");

        if (code.Length > 50)
            throw new InvalidOperationException(
                "Plan code cannot exceed 50 characters.");

        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("Plan name is required.");

        if (name.Length > 150)
            throw new InvalidOperationException(
                "Plan name cannot exceed 150 characters.");

        if (trialDays < 0)
            throw new InvalidOperationException(
                "Trial days cannot be negative.");

        if (gracePeriodDays < 0)
            throw new InvalidOperationException(
                "Grace period days cannot be negative.");
    }

    // =========================================================
    // MAPPING
    // =========================================================
    private static SubscriptionPlanResponseDto MapToResponse(
        SubscriptionPlan plan)
    {
        return new SubscriptionPlanResponseDto
        {
            SubscriptionPlanId = plan.SubscriptionPlanId,

            Code = plan.Code,
            Name = plan.Name,
            Description = plan.Description,

            TrialDays = plan.TrialDays,
            GracePeriodDays = plan.GracePeriodDays,
            DisplayOrder = plan.DisplayOrder,

            IsFree = plan.IsFree,
            IsPopular = plan.IsPopular,
            IsPublic = plan.IsPublic,
            IsDefault = plan.IsDefault,
            IsSystemPlan = plan.IsSystemPlan,

            IsActive = plan.IsActive,

            CreatedAt = plan.CreatedAt,
            CreatedBy = plan.CreatedBy,

            UpdatedAt = plan.UpdatedAt,
            UpdatedBy = plan.UpdatedBy
        };
    }

    public async Task<IEnumerable<SubscriptionPlanOnboardingDto>>
    GetOnboardingPlansAsync(
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.Now;

        // 1. Get active subscription plans
        var plans = await _context.SubscriptionPlans
            .AsNoTracking()
            .Where(x =>
                x.IsActive &&
                !x.IsDeleted &&
                x.IsPublic)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.SubscriptionPlanId)
            .ToListAsync(cancellationToken);

        var planIds = plans
            .Select(x => x.SubscriptionPlanId)
            .ToList();

        // 2. Get active monthly prices
        var prices = await _context.SubscriptionPlanPrices
            .AsNoTracking()
            .Where(x =>
                planIds.Contains(x.SubscriptionPlanId) &&
                x.BillingCycle == BillingCycle.Monthly &&
                x.CurrencyCode == "INR" &&
                x.IsActive &&
                !x.IsDeleted &&
                x.EffectiveFrom <= now &&
                (x.EffectiveTo == null || x.EffectiveTo > now))
            .OrderByDescending(x => x.EffectiveFrom)
            .ThenByDescending(x => x.SubscriptionPlanPriceId)
            .ToListAsync(cancellationToken);

        // 3. Get plan-wise features
        var features = await (
            from planFeature in _context.SubscriptionPlanFeatures
                .AsNoTracking()

            join feature in _context.SubscriptionFeatures
                .AsNoTracking()

            on planFeature.SubscriptionFeatureId
                equals feature.SubscriptionFeatureId

            where planIds.Contains(planFeature.SubscriptionPlanId)
                && planFeature.IsActive
                && !planFeature.IsDeleted
                && planFeature.IsEnabled
                && feature.IsActive
                && !feature.IsDeleted

            select new
            {
                planFeature.SubscriptionPlanId,
                feature.Code,
                planFeature.LimitValue,
                planFeature.IsUnlimited
            }
        ).ToListAsync(cancellationToken);

        var result = new List<SubscriptionPlanOnboardingDto>();

        // 4. Map plan, price and features
        foreach (var plan in plans)
        {
            var price = prices.FirstOrDefault(x =>
                x.SubscriptionPlanId == plan.SubscriptionPlanId);

            // Do not display plans without valid pricing
            if (price == null)
                continue;

            var planFeatures = features
                .Where(x =>
                    x.SubscriptionPlanId == plan.SubscriptionPlanId)
                .ToList();

            var users = planFeatures.FirstOrDefault(
                x => x.Code == "MAX_USERS");

            var branches = planFeatures.FirstOrDefault(
                x => x.Code == "MAX_BRANCHES");

            var storage = planFeatures.FirstOrDefault(
                x => x.Code == "STORAGE_MB");

            result.Add(new SubscriptionPlanOnboardingDto
            {
                SubscriptionPlanId = plan.SubscriptionPlanId,

                SubscriptionPlanPriceId =
                    price.SubscriptionPlanPriceId,

                Code = plan.Code,
                Name = plan.Name,
                Description = plan.Description,

                MonthlyPrice = price.SellingPrice,
                CurrencyCode = price.CurrencyCode,

                MaxUsers = users?.LimitValue,
                MaxBranches = branches?.LimitValue,

                StorageGb = storage?.LimitValue / 1024m,

                IsUsersUnlimited =
                    users?.IsUnlimited ?? false,

                IsBranchesUnlimited =
                    branches?.IsUnlimited ?? false,

                IsStorageUnlimited =
                    storage?.IsUnlimited ?? false,

                TrialDays = plan.TrialDays,
                IsFree = plan.IsFree,
                IsPopular = plan.IsPopular,
                IsActive = plan.IsActive
            });
        }

        return result;
    }
}
