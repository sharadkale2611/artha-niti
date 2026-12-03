using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Domain.Enums;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ArthaNiti.Infrastructure.Services;

public class SubscriptionPlanPriceService : ISubscriptionPlanPriceService
{
    private readonly ArthaNitiDbContext _context;
    private readonly ILogger<SubscriptionPlanPriceService> _logger;

    private static readonly string[] AllowedCurrencies =
    {
        "INR", "USD", "EUR", "GBP"
    };

    public SubscriptionPlanPriceService(
        ArthaNitiDbContext context,
        ILogger<SubscriptionPlanPriceService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // =========================================================
    // GET ALL
    // =========================================================
    public async Task<IEnumerable<SubscriptionPlanPriceResponseDto>> GetAllAsync()
    {
        var prices = await _context.SubscriptionPlanPrices
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.SubscriptionPlanId)
            .ThenBy(x => x.BillingCycle)
            .ThenByDescending(x => x.EffectiveFrom)
            .ToListAsync();

        return prices.Select(MapToResponse);
    }

    // =========================================================
    // GET BY PLAN ID
    // =========================================================
    public async Task<IEnumerable<SubscriptionPlanPriceResponseDto>> GetByPlanIdAsync(
        int subscriptionPlanId)
    {
        if (subscriptionPlanId <= 0)
            throw new InvalidOperationException("Invalid SubscriptionPlanId.");

        var planExists = await _context.SubscriptionPlans
            .AnyAsync(x => x.SubscriptionPlanId == subscriptionPlanId
                         && !x.IsDeleted);

        if (!planExists)
            throw new InvalidOperationException("Subscription plan not found.");

        var prices = await _context.SubscriptionPlanPrices
            .AsNoTracking()
            .Where(x => x.SubscriptionPlanId == subscriptionPlanId
                     && !x.IsDeleted)
            .OrderBy(x => x.BillingCycle)
            .ThenByDescending(x => x.EffectiveFrom)
            .ToListAsync();

        return prices.Select(MapToResponse);
    }

    // =========================================================
    // GET BY ID
    // =========================================================
    public async Task<SubscriptionPlanPriceResponseDto?> GetByIdAsync(int id)
    {
        if (id <= 0)
            throw new InvalidOperationException("Invalid price ID.");

        var price = await _context.SubscriptionPlanPrices
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.SubscriptionPlanPriceId == id
                                   && !x.IsDeleted);

        return price == null ? null : MapToResponse(price);
    }

    // =========================================================
    // CREATE
    // =========================================================
    public async Task<SubscriptionPlanPriceResponseDto> CreateAsync(
        SubscriptionPlanPriceCreateDto dto,
        string? createdBy)
    {
        ValidatePrice(
            dto.BillingCycle,
            dto.CurrencyCode,
            dto.OriginalPrice,
            dto.SellingPrice,
            dto.SetupFee,
            dto.TaxPercentage,
            dto.EffectiveFrom,
            dto.EffectiveTo);

        // Check Subscription Plan
        var planExists = await _context.SubscriptionPlans
            .AnyAsync(x => x.SubscriptionPlanId == dto.SubscriptionPlanId
                         && !x.IsDeleted);

        if (!planExists)
            throw new InvalidOperationException("Subscription plan not found.");

        var currency = dto.CurrencyCode.Trim().ToUpperInvariant();

        // Duplicate version check
        var duplicate = await _context.SubscriptionPlanPrices
            .AnyAsync(x =>
                x.SubscriptionPlanId == dto.SubscriptionPlanId &&
                x.BillingCycle == dto.BillingCycle &&
                x.CurrencyCode == currency &&
                x.EffectiveFrom == dto.EffectiveFrom &&
                !x.IsDeleted);

        if (duplicate)
            throw new InvalidOperationException(
                "Price version already exists for this plan, billing cycle, currency and effective date.");

        var price = new SubscriptionPlanPrice
        {
            SubscriptionPlanId = dto.SubscriptionPlanId,
            BillingCycle = dto.BillingCycle,
            CurrencyCode = currency,

            OriginalPrice = dto.OriginalPrice,
            SellingPrice = dto.SellingPrice,
            SetupFee = dto.SetupFee,
            TaxPercentage = dto.TaxPercentage,
            IsTaxInclusive = dto.IsTaxInclusive,

            EffectiveFrom = dto.EffectiveFrom,
            EffectiveTo = dto.EffectiveTo,

            IsActive = dto.IsActive,
            IsDeleted = false,

            CreatedAt = DateTime.Now,
            CreatedBy = createdBy
        };

        await _context.SubscriptionPlanPrices.AddAsync(price);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Subscription plan price created. PriceId: {PriceId}, PlanId: {PlanId}",
            price.SubscriptionPlanPriceId,
            price.SubscriptionPlanId);

        return MapToResponse(price);
    }

    // =========================================================
    // UPDATE
    // =========================================================
    public async Task<SubscriptionPlanPriceResponseDto> UpdateAsync(
        int id,
        SubscriptionPlanPriceUpdateDto dto,
        string? updatedBy)
    {
        var price = await _context.SubscriptionPlanPrices
            .FirstOrDefaultAsync(x => x.SubscriptionPlanPriceId == id
                                   && !x.IsDeleted);

        if (price == null)
            throw new InvalidOperationException("Subscription plan price not found.");

        ValidatePrice(
            dto.BillingCycle,
            dto.CurrencyCode,
            dto.OriginalPrice,
            dto.SellingPrice,
            dto.SetupFee,
            dto.TaxPercentage,
            dto.EffectiveFrom,
            dto.EffectiveTo);

        var currency = dto.CurrencyCode.Trim().ToUpperInvariant();

        // Duplicate version check (exclude current record)
        var duplicate = await _context.SubscriptionPlanPrices
            .AnyAsync(x =>
                x.SubscriptionPlanPriceId != id &&
                x.SubscriptionPlanId == price.SubscriptionPlanId &&
                x.BillingCycle == dto.BillingCycle &&
                x.CurrencyCode == currency &&
                x.EffectiveFrom == dto.EffectiveFrom &&
                !x.IsDeleted);

        if (duplicate)
            throw new InvalidOperationException(
                "Another price version already exists with the same effective date.");

        price.BillingCycle = dto.BillingCycle;
        price.CurrencyCode = currency;

        price.OriginalPrice = dto.OriginalPrice;
        price.SellingPrice = dto.SellingPrice;
        price.SetupFee = dto.SetupFee;
        price.TaxPercentage = dto.TaxPercentage;
        price.IsTaxInclusive = dto.IsTaxInclusive;

        price.EffectiveFrom = dto.EffectiveFrom;
        price.EffectiveTo = dto.EffectiveTo;

        price.IsActive = dto.IsActive;

        price.UpdatedAt = DateTime.Now;
        price.UpdatedBy = updatedBy;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Subscription plan price updated. PriceId: {PriceId}",
            id);

        return MapToResponse(price);
    }

    // =========================================================
    // DELETE (SOFT DELETE)
    // =========================================================
    public async Task<bool> DeleteAsync(int id, string? deletedBy)
    {
        var price = await _context.SubscriptionPlanPrices
            .FirstOrDefaultAsync(x => x.SubscriptionPlanPriceId == id
                                   && !x.IsDeleted);

        if (price == null)
            return false;

        price.IsDeleted = true;
        price.IsActive = false;
        price.UpdatedAt = DateTime.Now;
        price.UpdatedBy = deletedBy;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Subscription plan price deleted. PriceId: {PriceId}",
            id);

        return true;
    }

    // =========================================================
    // VALIDATION
    // =========================================================
    private static void ValidatePrice(
        BillingCycle billingCycle,
        string currencyCode,
        decimal originalPrice,
        decimal sellingPrice,
        decimal setupFee,
        decimal taxPercentage,
        DateTime effectiveFrom,
        DateTime? effectiveTo)
    {
        if (!Enum.IsDefined(typeof(BillingCycle), billingCycle))
            throw new InvalidOperationException("Invalid billing cycle.");

        if (string.IsNullOrWhiteSpace(currencyCode))
            throw new InvalidOperationException("Currency code is required.");

        var currency = currencyCode.Trim().ToUpperInvariant();

        if (!AllowedCurrencies.Contains(currency))
            throw new InvalidOperationException(
                "Currency must be INR, USD, EUR or GBP.");

        if (originalPrice < 0 || sellingPrice < 0 || setupFee < 0)
            throw new InvalidOperationException(
                "Prices and setup fee cannot be negative.");

        if (taxPercentage < 0 || taxPercentage > 100)
            throw new InvalidOperationException(
                "Tax percentage must be between 0 and 100.");

        if (effectiveTo.HasValue && effectiveTo.Value <= effectiveFrom)
            throw new InvalidOperationException(
                "EffectiveTo must be greater than EffectiveFrom.");
    }

    // =========================================================
    // MAPPING
    // =========================================================
    private static SubscriptionPlanPriceResponseDto MapToResponse(
        SubscriptionPlanPrice price)
    {
        return new SubscriptionPlanPriceResponseDto
        {
            SubscriptionPlanPriceId = price.SubscriptionPlanPriceId,
            SubscriptionPlanId = price.SubscriptionPlanId,

            BillingCycle = price.BillingCycle,
            BillingCycleName = price.BillingCycle.ToString(),

            CurrencyCode = price.CurrencyCode,

            OriginalPrice = price.OriginalPrice,
            SellingPrice = price.SellingPrice,
            SetupFee = price.SetupFee,
            TaxPercentage = price.TaxPercentage,
            IsTaxInclusive = price.IsTaxInclusive,

            EffectiveFrom = price.EffectiveFrom,
            EffectiveTo = price.EffectiveTo,

            IsActive = price.IsActive,
            IsDeleted = price.IsDeleted,

            CreatedAt = price.CreatedAt,
            CreatedBy = price.CreatedBy,
            UpdatedAt = price.UpdatedAt,
            UpdatedBy = price.UpdatedBy
        };
    }
}