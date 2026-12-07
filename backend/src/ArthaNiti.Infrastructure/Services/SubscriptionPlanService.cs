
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
    private const int MaximumIncludedModules = 11;
    private static readonly string[] AllowedCurrencies =
    {
        "INR", "USD", "EUR", "GBP"
    };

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

        var planIds = plans.Select(x => x.SubscriptionPlanId).ToArray();
        var now = DateTime.Now;
        var prices = await _context.SubscriptionPlanPrices
            .AsNoTracking()
            .Where(x =>
                planIds.Contains(x.SubscriptionPlanId) &&
                x.IsActive &&
                !x.IsDeleted &&
                x.EffectiveFrom <= now &&
                (x.EffectiveTo == null || x.EffectiveTo > now))
            .OrderByDescending(x => x.EffectiveFrom)
            .ThenByDescending(x => x.SubscriptionPlanPriceId)
            .ToListAsync();

        var limitCodes = new[] { "MAX_USERS", "MAX_BRANCHES", "STORAGE_MB" };
        var limits = await (
            from assignment in _context.SubscriptionPlanFeatures.AsNoTracking()
            join feature in _context.SubscriptionFeatures.AsNoTracking()
                on assignment.SubscriptionFeatureId equals feature.SubscriptionFeatureId
            where planIds.Contains(assignment.SubscriptionPlanId)
                && limitCodes.Contains(feature.Code)
                && assignment.IsActive
                && !assignment.IsDeleted
                && feature.IsActive
                && !feature.IsDeleted
            select new
            {
                assignment.SubscriptionPlanId,
                feature.Code,
                assignment.IsUnlimited,
                assignment.LimitValue
            }
        ).ToListAsync();

        return plans.Select(plan =>
        {
            var response = MapToResponse(plan);
            var planPrices = prices
                .Where(x => x.SubscriptionPlanId == plan.SubscriptionPlanId)
                .ToList();
            var monthlyPrice = planPrices.FirstOrDefault(x =>
                x.BillingCycle == BillingCycle.Monthly &&
                x.CurrencyCode == plan.CurrencyCode)
                ?? planPrices.FirstOrDefault(x =>
                    x.BillingCycle == BillingCycle.Monthly);
            var annualPrice = planPrices.FirstOrDefault(x =>
                x.BillingCycle == BillingCycle.Yearly &&
                x.CurrencyCode == plan.CurrencyCode)
                ?? planPrices.FirstOrDefault(x =>
                    x.BillingCycle == BillingCycle.Yearly);

            if (response.MonthlyPrice == 0 && monthlyPrice != null)
                response.MonthlyPrice = monthlyPrice.SellingPrice;
            if (response.AnnualPrice == 0 && annualPrice != null)
                response.AnnualPrice = annualPrice.SellingPrice;
            if (response.CurrencyCode == "INR" &&
                plan.CurrencyCode == "INR" &&
                (monthlyPrice?.CurrencyCode != null || annualPrice?.CurrencyCode != null))
            {
                response.CurrencyCode =
                    monthlyPrice?.CurrencyCode ?? annualPrice!.CurrencyCode;
            }

            var users = limits.FirstOrDefault(x =>
                x.SubscriptionPlanId == plan.SubscriptionPlanId &&
                x.Code == "MAX_USERS");
            if (!plan.IsUsersUnlimited && !plan.MaxUsers.HasValue && users != null)
            {
                response.MaxUsers = users.LimitValue;
                response.IsUsersUnlimited = users.IsUnlimited;
            }

            var branches = limits.FirstOrDefault(x =>
                x.SubscriptionPlanId == plan.SubscriptionPlanId &&
                x.Code == "MAX_BRANCHES");
            if (!plan.IsBranchesUnlimited && !plan.MaxBranches.HasValue && branches != null)
            {
                response.MaxBranches = branches.LimitValue;
                response.IsBranchesUnlimited = branches.IsUnlimited;
            }

            var storage = limits.FirstOrDefault(x =>
                x.SubscriptionPlanId == plan.SubscriptionPlanId &&
                x.Code == "STORAGE_MB");
            if (!plan.IsStorageUnlimited && !plan.StorageGb.HasValue && storage != null)
            {
                response.StorageGb = storage.LimitValue / 1024m;
                response.IsStorageUnlimited = storage.IsUnlimited;
            }

            return response;
        });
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
        ValidatePlanConfiguration(
            dto.MonthlyPrice,
            dto.AnnualPrice,
            dto.CurrencyCode,
            dto.MaxUsers,
            dto.IsUsersUnlimited,
            dto.MaxBranches,
            dto.IsBranchesUnlimited,
            dto.StorageGb,
            dto.IsStorageUnlimited,
            dto.ModulesIncluded,
            dto.IsFree);

        var codeExists = await _context.SubscriptionPlans
            .AnyAsync(x => x.Code == code);

        if (codeExists)
            throw new InvalidOperationException(
                $"Subscription plan code '{code}' already exists.");

        await using var transaction = await _context.Database.BeginTransactionAsync();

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

            MonthlyPrice = dto.MonthlyPrice,
            AnnualPrice = dto.AnnualPrice,
            CurrencyCode = dto.CurrencyCode.Trim().ToUpperInvariant(),
            MaxUsers = dto.IsUsersUnlimited ? null : dto.MaxUsers,
            IsUsersUnlimited = dto.IsUsersUnlimited,
            MaxBranches = dto.IsBranchesUnlimited ? null : dto.MaxBranches,
            IsBranchesUnlimited = dto.IsBranchesUnlimited,
            StorageGb = dto.IsStorageUnlimited ? null : dto.StorageGb,
            IsStorageUnlimited = dto.IsStorageUnlimited,
            ModulesIncluded = dto.ModulesIncluded,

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
        await SavePlanPricesAsync(plan, dto, createdBy);
        await SavePlanLimitsAsync(plan, dto, createdBy);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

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
        ValidatePlanConfiguration(
            dto.MonthlyPrice,
            dto.AnnualPrice,
            dto.CurrencyCode,
            dto.MaxUsers,
            dto.IsUsersUnlimited,
            dto.MaxBranches,
            dto.IsBranchesUnlimited,
            dto.StorageGb,
            dto.IsStorageUnlimited,
            dto.ModulesIncluded,
            dto.IsFree);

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

        await using var transaction = await _context.Database.BeginTransactionAsync();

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

        plan.MonthlyPrice = dto.MonthlyPrice;
        plan.AnnualPrice = dto.AnnualPrice;
        plan.CurrencyCode = dto.CurrencyCode.Trim().ToUpperInvariant();
        plan.MaxUsers = dto.IsUsersUnlimited ? null : dto.MaxUsers;
        plan.IsUsersUnlimited = dto.IsUsersUnlimited;
        plan.MaxBranches = dto.IsBranchesUnlimited ? null : dto.MaxBranches;
        plan.IsBranchesUnlimited = dto.IsBranchesUnlimited;
        plan.StorageGb = dto.IsStorageUnlimited ? null : dto.StorageGb;
        plan.IsStorageUnlimited = dto.IsStorageUnlimited;
        plan.ModulesIncluded = dto.ModulesIncluded;

        plan.IsFree = dto.IsFree;
        plan.IsPopular = dto.IsPopular;
        plan.IsPublic = dto.IsPublic;
        plan.IsDefault = dto.IsDefault;
        plan.IsActive = dto.IsActive;

        // Keep System Plan flag unchanged during update.
        plan.UpdatedAt = DateTime.Now;
        plan.UpdatedBy = updatedBy;

        await _context.SaveChangesAsync();
        await SavePlanPricesAsync(plan, dto, updatedBy);
        await SavePlanLimitsAsync(plan, dto, updatedBy);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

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

    private static void ValidatePlanConfiguration(
        decimal monthlyPrice,
        decimal annualPrice,
        string currencyCode,
        long? maxUsers,
        bool isUsersUnlimited,
        long? maxBranches,
        bool isBranchesUnlimited,
        decimal? storageGb,
        bool isStorageUnlimited,
        int modulesIncluded,
        bool isFree)
    {
        var currency = currencyCode.Trim().ToUpperInvariant();
        if (!AllowedCurrencies.Contains(currency))
            throw new InvalidOperationException(
                "Currency must be INR, USD, EUR or GBP.");

        if (monthlyPrice < 0 || annualPrice < 0)
            throw new InvalidOperationException("Plan prices cannot be negative.");

        if (isFree && (monthlyPrice != 0 || annualPrice != 0))
            throw new InvalidOperationException(
                "Free plans must have zero monthly and annual prices.");

        if ((!isUsersUnlimited && (!maxUsers.HasValue || maxUsers < 0)) ||
            (isUsersUnlimited && maxUsers.HasValue))
            throw new InvalidOperationException(
                "Set a non-negative user limit, or leave it empty when unlimited.");

        if ((!isBranchesUnlimited && (!maxBranches.HasValue || maxBranches < 0)) ||
            (isBranchesUnlimited && maxBranches.HasValue))
            throw new InvalidOperationException(
                "Set a non-negative branch limit, or leave it empty when unlimited.");

        if ((!isStorageUnlimited && (!storageGb.HasValue || storageGb < 0)) ||
            (isStorageUnlimited && storageGb.HasValue))
            throw new InvalidOperationException(
                "Set a non-negative storage limit, or leave it empty when unlimited.");

        if (modulesIncluded < 0 || modulesIncluded > MaximumIncludedModules)
            throw new InvalidOperationException(
                $"Modules included must be between 0 and {MaximumIncludedModules}.");
    }

    private async Task SavePlanPricesAsync(
        SubscriptionPlan plan,
        SubscriptionPlanCreateDto dto,
        string? changedBy)
    {
        var now = DateTime.Now;
        var currencyCode = dto.CurrencyCode.Trim().ToUpperInvariant();

        await SavePlanPriceAsync(
            plan, BillingCycle.Monthly, dto.MonthlyPrice, currencyCode, now, changedBy);
        await SavePlanPriceAsync(
            plan, BillingCycle.Yearly, dto.AnnualPrice, currencyCode, now, changedBy);
    }

    private async Task SavePlanPriceAsync(
        SubscriptionPlan plan,
        BillingCycle billingCycle,
        decimal amount,
        string currencyCode,
        DateTime now,
        string? changedBy)
    {
        var currentPrice = await _context.SubscriptionPlanPrices
            .Where(x =>
                x.SubscriptionPlanId == plan.SubscriptionPlanId &&
                x.BillingCycle == billingCycle &&
                x.CurrencyCode == currencyCode &&
                x.IsActive &&
                !x.IsDeleted &&
                x.EffectiveFrom <= now &&
                (x.EffectiveTo == null || x.EffectiveTo > now))
            .OrderByDescending(x => x.EffectiveFrom)
            .FirstOrDefaultAsync();

        if (currentPrice?.SellingPrice == amount)
            return;

        var effectiveFrom = now;
        if (currentPrice != null)
        {
            effectiveFrom = now > currentPrice.EffectiveFrom
                ? now
                : currentPrice.EffectiveFrom.AddSeconds(1);
            currentPrice.EffectiveTo = effectiveFrom;
            currentPrice.IsActive = false;
            currentPrice.UpdatedAt = now;
            currentPrice.UpdatedBy = changedBy;
        }

        var duplicateStart = await _context.SubscriptionPlanPrices.AnyAsync(x =>
            x.SubscriptionPlanId == plan.SubscriptionPlanId &&
            x.BillingCycle == billingCycle &&
            x.CurrencyCode == currencyCode &&
            x.EffectiveFrom == effectiveFrom &&
            !x.IsDeleted);
        if (duplicateStart)
        {
            effectiveFrom = effectiveFrom.AddSeconds(1);
        }

        _context.SubscriptionPlanPrices.Add(new SubscriptionPlanPrice
        {
            SubscriptionPlanId = plan.SubscriptionPlanId,
            BillingCycle = billingCycle,
            CurrencyCode = currencyCode,
            OriginalPrice = amount,
            SellingPrice = amount,
            SetupFee = 0,
            TaxPercentage = 0,
            IsTaxInclusive = false,
            EffectiveFrom = effectiveFrom,
            IsActive = true,
            IsDeleted = false,
            CreatedAt = now,
            CreatedBy = changedBy
        });
    }

    private async Task SavePlanLimitsAsync(
        SubscriptionPlan plan,
        SubscriptionPlanCreateDto dto,
        string? changedBy)
    {
        var limitDefinitions = new[]
        {
            (Code: "MAX_USERS", Value: dto.IsUsersUnlimited ? null : dto.MaxUsers, IsUnlimited: dto.IsUsersUnlimited),
            (Code: "MAX_BRANCHES", Value: dto.IsBranchesUnlimited ? null : dto.MaxBranches, IsUnlimited: dto.IsBranchesUnlimited),
            (Code: "STORAGE_MB", Value: dto.IsStorageUnlimited ? null : (long?)decimal.ToInt64(decimal.Round(dto.StorageGb!.Value * 1024m, 0, MidpointRounding.AwayFromZero)), IsUnlimited: dto.IsStorageUnlimited),
            (Code: "MAX_MODULES", Value: (long?)dto.ModulesIncluded, IsUnlimited: false)
        };
        var featureCodes = limitDefinitions.Select(x => x.Code).ToArray();
        var features = await _context.SubscriptionFeatures
            .Where(x => featureCodes.Contains(x.Code) && !x.IsDeleted)
            .ToListAsync();

        var now = DateTime.Now;
        foreach (var definition in limitDefinitions)
        {
            var feature = features.FirstOrDefault(x => x.Code == definition.Code);
            if (feature == null)
            {
                _logger.LogWarning(
                    "Skipping plan limit feature {FeatureCode}; it is not configured.",
                    definition.Code);
                continue;
            }

            if (feature.FeatureType != SubscriptionFeatureType.NumericLimit)
                throw new InvalidOperationException(
                    $"Required numeric subscription feature '{definition.Code}' is not configured.");

            var assignment = await _context.SubscriptionPlanFeatures
                .FirstOrDefaultAsync(x =>
                    x.SubscriptionPlanId == plan.SubscriptionPlanId &&
                    x.SubscriptionFeatureId == feature.SubscriptionFeatureId);

            if (assignment == null)
            {
                assignment = new SubscriptionPlanFeature
                {
                    SubscriptionPlanId = plan.SubscriptionPlanId,
                    SubscriptionFeatureId = feature.SubscriptionFeatureId,
                    CreatedAt = now,
                    CreatedBy = changedBy
                };
                _context.SubscriptionPlanFeatures.Add(assignment);
            }
            else
            {
                assignment.UpdatedAt = now;
                assignment.UpdatedBy = changedBy;
            }

            assignment.IsEnabled = true;
            assignment.IsUnlimited = definition.IsUnlimited;
            assignment.LimitValue = definition.Value;
            assignment.FeatureValue = null;
            assignment.ResetPeriod = FeatureResetPeriod.None;
            assignment.IsActive = true;
            assignment.IsDeleted = false;
        }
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

            MonthlyPrice = plan.MonthlyPrice,
            AnnualPrice = plan.AnnualPrice,
            CurrencyCode = plan.CurrencyCode,
            MaxUsers = plan.MaxUsers,
            IsUsersUnlimited = plan.IsUsersUnlimited,
            MaxBranches = plan.MaxBranches,
            IsBranchesUnlimited = plan.IsBranchesUnlimited,
            StorageGb = plan.StorageGb,
            IsStorageUnlimited = plan.IsStorageUnlimited,
            ModulesIncluded = plan.ModulesIncluded,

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

                MaxUsers = plan.IsUsersUnlimited
                    ? null
                    : plan.MaxUsers ?? users?.LimitValue,
                MaxBranches = plan.IsBranchesUnlimited
                    ? null
                    : plan.MaxBranches ?? branches?.LimitValue,
                StorageGb = plan.IsStorageUnlimited
                    ? null
                    : plan.StorageGb ?? storage?.LimitValue / 1024m,

                IsUsersUnlimited =
                    plan.IsUsersUnlimited || (users?.IsUnlimited ?? false),
                IsBranchesUnlimited =
                    plan.IsBranchesUnlimited || (branches?.IsUnlimited ?? false),
                IsStorageUnlimited =
                    plan.IsStorageUnlimited || (storage?.IsUnlimited ?? false),

                TrialDays = plan.TrialDays,
                IsFree = plan.IsFree,
                IsPopular = plan.IsPopular,
                IsActive = plan.IsActive
            });
        }

        return result;
    }
}
