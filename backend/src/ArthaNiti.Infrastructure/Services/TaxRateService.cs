
using ArthaNiti.Application.TaxRates.DTOs;
using ArthaNiti.Application.TaxRates.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ArthaNiti.Infrastructure.Services;

public class TaxRateService : ITaxRateService
{
    private readonly ArthaNitiDbContext _context;
    private readonly ILogger<TaxRateService> _logger;

    public TaxRateService(
        ArthaNitiDbContext context,
        ILogger<TaxRateService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // CREATE
    public async Task<TaxRateResponseDto> CreateAsync(
        int tenantId,
        string currentUserId,
        TaxRateCreateDto dto)
    {
        ValidateTaxRate(
            dto.TaxName,
            dto.TaxComponent,
            dto.Rate,
            dto.EffectiveFrom,
            dto.EffectiveTo);

        string taxName = dto.TaxName.Trim();

        bool nameExists = await _context.TaxRates.AnyAsync(x =>
            x.TenantId == tenantId &&
            x.TaxName.ToLower() == taxName.ToLower() &&
            !x.IsDeleted);

        if (nameExists)
        {
            _logger.LogWarning(
                "Tax rate creation failed. Duplicate name: {TaxName}, TenantId: {TenantId}",
                taxName,
                tenantId);

            throw new InvalidOperationException(
                "Tax rate name already exists.");
        }

        var taxRate = new TaxRate
        {
            TenantId = tenantId,

            TaxName = taxName,

            TaxComponent = dto.TaxComponent.Trim(),

            TaxType = dto.TaxType?.Trim(),

            Rate = dto.Rate,

            EffectiveFrom = dto.EffectiveFrom,

            EffectiveTo = dto.EffectiveTo,

            Description = dto.Description?.Trim(),

            IsSystemDefault = false,

            IsActive = dto.IsActive,

            IsDeleted = false,

            CreatedAt = DateTime.UtcNow,

            CreatedBy = currentUserId
        };

        _context.TaxRates.Add(taxRate);

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Tax rate created successfully. TaxRateId: {TaxRateId}, TenantId: {TenantId}",
            taxRate.TaxRateId,
            tenantId);

        return MapToResponse(taxRate);
    }

    // GET ALL
    public async Task<List<TaxRateResponseDto>> GetAllAsync(
        int tenantId)
    {
        var taxRates = await _context.TaxRates
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                !x.IsDeleted)
            .OrderBy(x => x.TaxRateId)
            .ToListAsync();

        return taxRates
            .Select(MapToResponse)
            .ToList();
    }

    // GET BY ID
    public async Task<TaxRateResponseDto?> GetByIdAsync(
        int taxRateId,
        int tenantId)
    {
        var taxRate = await _context.TaxRates
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.TaxRateId == taxRateId &&
                x.TenantId == tenantId &&
                !x.IsDeleted);

        return taxRate == null
            ? null
            : MapToResponse(taxRate);
    }

    // UPDATE
    public async Task<TaxRateResponseDto?> UpdateAsync(
        int taxRateId,
        int tenantId,
        string currentUserId,
        TaxRateUpdateDto dto)
    {
        ValidateTaxRate(
            dto.TaxName,
            dto.TaxComponent,
            dto.Rate,
            dto.EffectiveFrom,
            dto.EffectiveTo);

        var taxRate = await _context.TaxRates
            .FirstOrDefaultAsync(x =>
                x.TaxRateId == taxRateId &&
                x.TenantId == tenantId &&
                !x.IsDeleted);

        if (taxRate == null)
            return null;

        // SYSTEM DEFAULT PROTECTION
        if (taxRate.IsSystemDefault)
            throw new InvalidOperationException(
                "System default tax rates cannot be modified.");

        string taxName = dto.TaxName.Trim();

        bool nameExists = await _context.TaxRates.AnyAsync(x =>
            x.TaxRateId != taxRateId &&
            x.TenantId == tenantId &&
            x.TaxName.ToLower() == taxName.ToLower() &&
            !x.IsDeleted);

        if (nameExists)
        {
            _logger.LogWarning(
                "Tax rate update failed. Duplicate name: {TaxName}, TenantId: {TenantId}",
                taxName,
                tenantId);

            throw new InvalidOperationException(
                "Tax rate name already exists.");
        }

        taxRate.TaxName = taxName;

        taxRate.TaxComponent = dto.TaxComponent.Trim();

        taxRate.TaxType = dto.TaxType?.Trim();

        taxRate.Rate = dto.Rate;

        taxRate.EffectiveFrom = dto.EffectiveFrom;

        taxRate.EffectiveTo = dto.EffectiveTo;

        taxRate.Description = dto.Description?.Trim();

        taxRate.IsActive = dto.IsActive;

        taxRate.UpdatedAt = DateTime.UtcNow;

        taxRate.UpdatedBy = currentUserId;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Tax rate updated successfully. TaxRateId: {TaxRateId}, TenantId: {TenantId}",
            taxRateId,
            tenantId);

        return MapToResponse(taxRate);
    }

    // DELETE (SOFT DELETE)
    public async Task<bool> DeleteAsync(
        int taxRateId,
        int tenantId,
        string currentUserId)
    {
        var taxRate = await _context.TaxRates
            .FirstOrDefaultAsync(x =>
                x.TaxRateId == taxRateId &&
                x.TenantId == tenantId &&
                !x.IsDeleted);

        if (taxRate == null)
            return false;

        // SYSTEM DEFAULT PROTECTION
        if (taxRate.IsSystemDefault)
            throw new InvalidOperationException(
                "System default tax rates cannot be deleted.");

        taxRate.IsDeleted = true;

        taxRate.IsActive = false;

        taxRate.UpdatedAt = DateTime.UtcNow;

        taxRate.UpdatedBy = currentUserId;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Tax rate deleted successfully. TaxRateId: {TaxRateId}, TenantId: {TenantId}",
            taxRateId,
            tenantId);

        return true;
    }

    // VALIDATION
    private static void ValidateTaxRate(
        string? taxName,
        string? taxComponent,
        decimal rate,
        DateTime effectiveFrom,
        DateTime? effectiveTo)
    {
        if (string.IsNullOrWhiteSpace(taxName))
            throw new ArgumentException(
                "Tax name is required.");

        if (string.IsNullOrWhiteSpace(taxComponent))
            throw new ArgumentException(
                "Tax component is required.");

        if (rate < 0 || rate > 999999.99m)
            throw new ArgumentException(
                "Tax rate must be between 0 and 999999.99.");

        if (effectiveFrom == default)
            throw new ArgumentException(
                "Valid EffectiveFrom date is required.");

        if (effectiveTo.HasValue &&
            effectiveTo.Value.Date < effectiveFrom.Date)
        {
            throw new ArgumentException(
                "EffectiveTo cannot be earlier than EffectiveFrom.");
        }
    }

    // ENTITY TO RESPONSE DTO
    private static TaxRateResponseDto MapToResponse(
        TaxRate taxRate)
    {
        return new TaxRateResponseDto
        {
            TaxRateId = taxRate.TaxRateId,

            TenantId = taxRate.TenantId,

            TaxName = taxRate.TaxName,

            TaxComponent = taxRate.TaxComponent,

            TaxType = taxRate.TaxType,

            Rate = taxRate.Rate,

            EffectiveFrom = taxRate.EffectiveFrom,

            EffectiveTo = taxRate.EffectiveTo,

            Description = taxRate.Description,

            IsSystemDefault = taxRate.IsSystemDefault,

            IsActive = taxRate.IsActive,

            IsDeleted = taxRate.IsDeleted,

            CreatedAt = taxRate.CreatedAt,

            CreatedBy = taxRate.CreatedBy,

            UpdatedAt = taxRate.UpdatedAt,

            UpdatedBy = taxRate.UpdatedBy
        };
    }
}
