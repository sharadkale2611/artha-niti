
using ArthaNiti.Application.InvoiceItems.DTOs;
using ArthaNiti.Application.InvoiceItems.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ArthaNiti.Infrastructure.Services;

public class TenantInvoiceItemService : ITenantInvoiceItemService
{
    private readonly ArthaNitiDbContext _context;

    public TenantInvoiceItemService(ArthaNitiDbContext context)
    {
        _context = context;
    }

    // GET ALL
    public async Task<IEnumerable<TenantInvoiceItemResponseDto>> GetAllAsync(
        int? tenantId, int? invoiceId)
    {
        var query = _context.TenantInvoiceItems
            .AsNoTracking()
            .Where(x => !x.IsDeleted);

        if (tenantId.HasValue)
        {
            query = query.Where(x => x.TenantId == tenantId.Value);
        }

        if (invoiceId.HasValue)
        {
            query = query.Where(x => x.InvoiceId == invoiceId.Value);
        }

        var items = await query
            .OrderByDescending(x => x.InvoiceItemId)
            .ToListAsync();

        return items.Select(MapResponse).ToList();
    }

    // GET BY ID
    public async Task<TenantInvoiceItemResponseDto?> GetByIdAsync(int id)
    {
        var item = await _context.TenantInvoiceItems
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.InvoiceItemId == id &&
                !x.IsDeleted);

        return item == null ? null : MapResponse(item);
    }

    // GET BY INVOICE ID
    public async Task<IEnumerable<TenantInvoiceItemResponseDto>>
        GetByInvoiceIdAsync(int invoiceId)
    {
        var items = await _context.TenantInvoiceItems
            .AsNoTracking()
            .Where(x =>
                x.InvoiceId == invoiceId &&
                !x.IsDeleted)
            .OrderBy(x => x.InvoiceItemId)
            .ToListAsync();

        return items.Select(MapResponse).ToList();
    }

    // CREATE
    public async Task<TenantInvoiceItemResponseDto> CreateAsync(
        CreateTenantInvoiceItemDto dto,
        string? userId)
    {
        var invoice = await _context.TenantInvoices
            .FirstOrDefaultAsync(x =>
                x.InvoiceId == dto.InvoiceId &&
                x.TenantId == dto.TenantId &&
                !x.IsDeleted);

        if (invoice == null)
        {
            throw new InvalidOperationException(
                "Invoice not found for the selected tenant.");
        }

        ValidateAmounts(
            dto.Quantity,
            dto.UnitPrice,
            dto.DiscountValue,
            dto.DiscountAmount,
            dto.TaxRate,
            dto.CGSTAmount,
            dto.SGSTAmount,
            dto.IGSTAmount);

        var amount = Math.Round(
            dto.Quantity * dto.UnitPrice, 2);

        var taxableAmount = Math.Round(
            amount - dto.DiscountAmount, 2);

        if (taxableAmount < 0)
        {
            throw new InvalidOperationException(
                "Discount amount cannot exceed item amount.");
        }

        var totalTax = Math.Round(
            dto.CGSTAmount +
            dto.SGSTAmount +
            dto.IGSTAmount, 2);

        var item = new TenantInvoiceItem
        {
            InvoiceId = dto.InvoiceId,
            TenantId = dto.TenantId,
            SubscriptionPlanId = dto.SubscriptionPlanId,

            ItemDescription = dto.ItemDescription.Trim(),

            Quantity = dto.Quantity,
            UnitPrice = dto.UnitPrice,
            Amount = amount,

            DiscountType = dto.DiscountType,
            DiscountValue = dto.DiscountValue,
            DiscountAmount = dto.DiscountAmount,

            TaxableAmount = taxableAmount,
            TaxRate = dto.TaxRate,

            CGSTAmount = dto.CGSTAmount,
            SGSTAmount = dto.SGSTAmount,
            IGSTAmount = dto.IGSTAmount,

            TotalTaxAmount = totalTax,
            TotalAmount = Math.Round(
                taxableAmount + totalTax, 2),

            IsDeleted = false,

            CreatedAt = DateTime.Now,
            CreatedBy = userId
        };

        await _context.TenantInvoiceItems.AddAsync(item);

        await _context.SaveChangesAsync();

        return MapResponse(item);
    }

    // UPDATE
    public async Task<bool> UpdateAsync(
        int id,
        UpdateTenantInvoiceItemDto dto,
        string? userId)
    {
        var item = await _context.TenantInvoiceItems
            .FirstOrDefaultAsync(x =>
                x.InvoiceItemId == id &&
                !x.IsDeleted);

        if (item == null)
        {
            return false;
        }

        ValidateAmounts(
            dto.Quantity,
            dto.UnitPrice,
            dto.DiscountValue,
            dto.DiscountAmount,
            dto.TaxRate,
            dto.CGSTAmount,
            dto.SGSTAmount,
            dto.IGSTAmount);

        var amount = Math.Round(
            dto.Quantity * dto.UnitPrice, 2);

        var taxableAmount = Math.Round(
            amount - dto.DiscountAmount, 2);

        if (taxableAmount < 0)
        {
            throw new InvalidOperationException(
                "Discount amount cannot exceed item amount.");
        }

        var totalTax = Math.Round(
            dto.CGSTAmount +
            dto.SGSTAmount +
            dto.IGSTAmount, 2);

        item.SubscriptionPlanId = dto.SubscriptionPlanId;

        item.ItemDescription = dto.ItemDescription.Trim();

        item.Quantity = dto.Quantity;
        item.UnitPrice = dto.UnitPrice;
        item.Amount = amount;

        item.DiscountType = dto.DiscountType;
        item.DiscountValue = dto.DiscountValue;
        item.DiscountAmount = dto.DiscountAmount;

        item.TaxableAmount = taxableAmount;
        item.TaxRate = dto.TaxRate;

        item.CGSTAmount = dto.CGSTAmount;
        item.SGSTAmount = dto.SGSTAmount;
        item.IGSTAmount = dto.IGSTAmount;

        item.TotalTaxAmount = totalTax;
        item.TotalAmount = Math.Round(
            taxableAmount + totalTax, 2);

        item.UpdatedAt = DateTime.Now;
        item.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        return true;
    }

    // SOFT DELETE
    public async Task<bool> DeleteAsync(int id, string? userId)
    {
        var item = await _context.TenantInvoiceItems
            .FirstOrDefaultAsync(x =>
                x.InvoiceItemId == id &&
                !x.IsDeleted);

        if (item == null)
        {
            return false;
        }

        item.IsDeleted = true;
        item.UpdatedAt = DateTime.Now;
        item.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        return true;
    }

    // VALIDATION
    private static void ValidateAmounts(
        decimal quantity,
        decimal unitPrice,
        decimal discountValue,
        decimal discountAmount,
        decimal taxRate,
        decimal cgst,
        decimal sgst,
        decimal igst)
    {
        if (quantity <= 0)
            throw new InvalidOperationException(
                "Quantity must be greater than zero.");

        if (unitPrice < 0)
            throw new InvalidOperationException(
                "Unit price cannot be negative.");

        if (discountValue < 0 || discountAmount < 0)
            throw new InvalidOperationException(
                "Discount cannot be negative.");

        if (taxRate < 0 || taxRate > 100)
            throw new InvalidOperationException(
                "Tax rate must be between 0 and 100.");

        if (cgst < 0 || sgst < 0 || igst < 0)
            throw new InvalidOperationException(
                "Tax amounts cannot be negative.");
    }

    // RESPONSE MAPPING
    private static TenantInvoiceItemResponseDto MapResponse(
        TenantInvoiceItem x)
    {
        return new TenantInvoiceItemResponseDto
        {
            InvoiceItemId = x.InvoiceItemId,
            InvoiceId = x.InvoiceId,
            TenantId = x.TenantId,
            SubscriptionPlanId = x.SubscriptionPlanId,

            ItemDescription = x.ItemDescription,

            Quantity = x.Quantity,
            UnitPrice = x.UnitPrice,
            Amount = x.Amount,

            DiscountType = x.DiscountType,
            DiscountValue = x.DiscountValue,
            DiscountAmount = x.DiscountAmount,

            TaxableAmount = x.TaxableAmount,
            TaxRate = x.TaxRate,

            CGSTAmount = x.CGSTAmount,
            SGSTAmount = x.SGSTAmount,
            IGSTAmount = x.IGSTAmount,

            TotalTaxAmount = x.TotalTaxAmount,
            TotalAmount = x.TotalAmount,

            CreatedAt = x.CreatedAt,
            UpdatedAt = x.UpdatedAt
        };
    }
}
