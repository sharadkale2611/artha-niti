
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.TaxGroupDetails.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ArthaNiti.Infrastructure.Services;

public class TaxGroupDetailService : ITaxGroupDetailService
{
    private readonly ArthaNitiDbContext _context;

    public TaxGroupDetailService(ArthaNitiDbContext context)
    {
        _context = context;
    }

    private IQueryable<TaxGroupDetailResponseDto> Query(int tenantId)
    {
        return
            from detail in _context.TaxGroupDetails.AsNoTracking()
            join taxGroup in _context.TaxGroups
                on detail.TaxGroupId equals taxGroup.TaxGroupId
            join rate in _context.TaxRates
                on detail.TaxRateId equals rate.TaxRateId
            where detail.TenantId == tenantId
                  && !detail.IsDeleted
                  && taxGroup.TenantId == tenantId
                  && !taxGroup.IsDeleted
                  && rate.TenantId == tenantId
                  && !rate.IsDeleted
            select new TaxGroupDetailResponseDto
            {
                TaxGroupDetailId = detail.TaxGroupDetailId,
                TaxGroupId = detail.TaxGroupId,
                TaxGroupName = taxGroup.GroupName,
                TaxRateId = detail.TaxRateId,
                TaxName = rate.TaxName,
                TaxComponent = rate.TaxComponent,
                TaxType = rate.TaxType,
                Rate = rate.Rate,
                Sequence = detail.Sequence,
                IsActive = detail.IsActive,
                CreatedAt = detail.CreatedAt
            };
    }

    public async Task<IEnumerable<TaxGroupDetailResponseDto>> GetAllAsync(
        int tenantId, int? taxGroupId)
    {
        var query = Query(tenantId);

        if (taxGroupId.HasValue)
        {
            query = query.Where(
                x => x.TaxGroupId == taxGroupId.Value);
        }

        return await query
            .OrderBy(x => x.Sequence)
            .ToListAsync();
    }

    public async Task<TaxGroupDetailResponseDto?> GetByIdAsync(
        int id, int tenantId)
    {
        return await Query(tenantId)
            .FirstOrDefaultAsync(
                x => x.TaxGroupDetailId == id);
    }

    private async Task<bool> ValidReferencesAsync(
        int tenantId, int taxGroupId, int taxRateId)
    {
        var validGroup = await _context.TaxGroups.AnyAsync(x =>
            x.TaxGroupId == taxGroupId &&
            x.TenantId == tenantId &&
            x.IsActive &&
            !x.IsDeleted);

        var validRate = await _context.TaxRates.AnyAsync(x =>
            x.TaxRateId == taxRateId &&
            x.TenantId == tenantId &&
            x.IsActive &&
            !x.IsDeleted);

        return validGroup && validRate;
    }

    public async Task<TaxGroupDetailResponseDto> CreateAsync(
        TaxGroupDetailCreateDto dto,
        int tenantId,
        string? userId)
    {
        if (!await ValidReferencesAsync(
            tenantId, dto.TaxGroupId, dto.TaxRateId))
        {
            throw new InvalidOperationException(
                "Select an active Tax Group and Tax Rate for this tenant.");
        }

        if (await _context.TaxGroupDetails.AnyAsync(x =>
            x.TenantId == tenantId &&
            x.TaxGroupId == dto.TaxGroupId &&
            x.TaxRateId == dto.TaxRateId &&
            !x.IsDeleted))
        {
            throw new InvalidOperationException(
                "This Tax Rate is already mapped to the Tax Group.");
        }

        var entity = new TaxGroupDetail
        {
            TenantId = tenantId,
            TaxGroupId = dto.TaxGroupId,
            TaxRateId = dto.TaxRateId,
            Sequence = dto.Sequence,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };

        _context.TaxGroupDetails.Add(entity);

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(
            entity.TaxGroupDetailId, tenantId))!;
    }

    public async Task<TaxGroupDetailResponseDto?> UpdateAsync(
        int id,
        TaxGroupDetailUpdateDto dto,
        int tenantId,
        string? userId)
    {
        var entity = await _context.TaxGroupDetails
            .FirstOrDefaultAsync(x =>
                x.TaxGroupDetailId == id &&
                x.TenantId == tenantId &&
                !x.IsDeleted);

        if (entity == null)
            return null;

        if (!await ValidReferencesAsync(
            tenantId, dto.TaxGroupId, dto.TaxRateId))
        {
            throw new InvalidOperationException(
                "Select an active Tax Group and Tax Rate for this tenant.");
        }

        if (await _context.TaxGroupDetails.AnyAsync(x =>
            x.TenantId == tenantId &&
            x.TaxGroupId == dto.TaxGroupId &&
            x.TaxRateId == dto.TaxRateId &&
            x.TaxGroupDetailId != id &&
            !x.IsDeleted))
        {
            throw new InvalidOperationException(
                "This Tax Rate is already mapped to the Tax Group.");
        }

        entity.TaxGroupId = dto.TaxGroupId;
        entity.TaxRateId = dto.TaxRateId;
        entity.Sequence = dto.Sequence;
        entity.IsActive = dto.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;
        entity.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        return await GetByIdAsync(id, tenantId);
    }

    public async Task<bool> DeleteAsync(
        int id,
        int tenantId,
        string? userId)
    {
        var entity = await _context.TaxGroupDetails
            .FirstOrDefaultAsync(x =>
                x.TaxGroupDetailId == id &&
                x.TenantId == tenantId &&
                !x.IsDeleted);

        if (entity == null)
            return false;

        entity.IsDeleted = true;
        entity.IsActive = false;
        entity.UpdatedAt = DateTime.UtcNow;
        entity.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        return true;
    }
}
