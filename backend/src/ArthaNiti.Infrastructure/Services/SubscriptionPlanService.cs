
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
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
}
