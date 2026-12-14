
using ArthaNiti.Application.TenantInvoices.DTOs;
using ArthaNiti.Application.TenantInvoices.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Domain.Enums;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ArthaNiti.Infrastructure.Services;

public class TenantInvoiceService : ITenantInvoiceService
{
    private readonly ArthaNitiDbContext _context;
    private readonly ILogger<TenantInvoiceService> _logger;

    public TenantInvoiceService(
        ArthaNitiDbContext context,
        ILogger<TenantInvoiceService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // CREATE
    public async Task<TenantInvoiceResponseDto> CreateAsync(
        string currentUserId,
        TenantInvoiceCreateDto dto)
    {
        ValidateData(
            dto.BillingPeriodStart,
            dto.BillingPeriodEnd,
            dto.SubTotal,
            dto.DiscountAmount,
            dto.CGSTAmount,
            dto.SGSTAmount,
            dto.IGSTAmount,
            dto.PaidAmount,
            dto.Status);

        string invoiceNumber = GenerateInvoiceNumber();

        var invoice = new TenantInvoice
        {
            TenantId = dto.TenantId,
            SubscriptionId = dto.SubscriptionId,

            InvoiceNumber = invoiceNumber,

            BillingPeriodStart = dto.BillingPeriodStart,
            BillingPeriodEnd = dto.BillingPeriodEnd,

            InvoiceDate = DateTime.Today,
            DueDate = dto.DueDate,

            SubTotal = dto.SubTotal,
            DiscountAmount = dto.DiscountAmount,

            TaxableAmount = dto.SubTotal - dto.DiscountAmount,

            CGSTAmount = dto.CGSTAmount,
            SGSTAmount = dto.SGSTAmount,
            IGSTAmount = dto.IGSTAmount,

            TotalTaxAmount =
                dto.CGSTAmount +
                dto.SGSTAmount +
                dto.IGSTAmount,

            GrandTotal =
                (dto.SubTotal - dto.DiscountAmount) +
                dto.CGSTAmount +
                dto.SGSTAmount +
                dto.IGSTAmount,

            PaidAmount = dto.PaidAmount,

            BalanceAmount =
                ((dto.SubTotal - dto.DiscountAmount) +
                dto.CGSTAmount +
                dto.SGSTAmount +
                dto.IGSTAmount) - dto.PaidAmount,

            CurrencyCode = dto.CurrencyCode.Trim().ToUpper(),

            Status = dto.Status,

            Notes = dto.Notes,

            IsDeleted = false,

            CreatedAt = DateTime.Now,
            CreatedBy = currentUserId
        };

        ValidatePaymentStatus(invoice);

        _context.TenantInvoices.Add(invoice);

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Tenant invoice created. InvoiceId: {InvoiceId}, InvoiceNumber: {InvoiceNumber}",
            invoice.InvoiceId,
            invoice.InvoiceNumber);

        return MapToResponse(invoice);
    }

    // GET ALL
    public async Task<List<TenantInvoiceResponseDto>> GetAllAsync()
    {
        var invoices = await _context.TenantInvoices
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.InvoiceDate)
            .ThenByDescending(x => x.InvoiceId)
            .ToListAsync();

        return invoices
            .Select(MapToResponse)
            .ToList();
    }

    // GET BY ID
    public async Task<TenantInvoiceResponseDto?> GetByIdAsync(
        int invoiceId)
    {
        var invoice = await _context.TenantInvoices
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.InvoiceId == invoiceId &&
                !x.IsDeleted);

        return invoice == null
            ? null
            : MapToResponse(invoice);
    }

    // UPDATE
    public async Task<TenantInvoiceResponseDto?> UpdateAsync(
        int invoiceId,
        string currentUserId,
        TenantInvoiceUpdateDto dto)
    {
        var invoice = await _context.TenantInvoices
            .FirstOrDefaultAsync(x =>
                x.InvoiceId == invoiceId &&
                !x.IsDeleted);

        if (invoice == null)
            return null;

        if (invoice.Status == TenantInvoiceStatus.Paid)
        {
            throw new InvalidOperationException(
                "Paid invoices cannot be updated.");
        }

        ValidateData(
            dto.BillingPeriodStart,
            dto.BillingPeriodEnd,
            dto.SubTotal,
            dto.DiscountAmount,
            dto.CGSTAmount,
            dto.SGSTAmount,
            dto.IGSTAmount,
            dto.PaidAmount,
            dto.Status);

        invoice.SubscriptionId = dto.SubscriptionId;

        invoice.BillingPeriodStart = dto.BillingPeriodStart;
        invoice.BillingPeriodEnd = dto.BillingPeriodEnd;

        invoice.DueDate = dto.DueDate;

        invoice.SubTotal = dto.SubTotal;
        invoice.DiscountAmount = dto.DiscountAmount;

        invoice.TaxableAmount =
            dto.SubTotal - dto.DiscountAmount;

        invoice.CGSTAmount = dto.CGSTAmount;
        invoice.SGSTAmount = dto.SGSTAmount;
        invoice.IGSTAmount = dto.IGSTAmount;

        invoice.TotalTaxAmount =
            dto.CGSTAmount +
            dto.SGSTAmount +
            dto.IGSTAmount;

        invoice.GrandTotal =
            invoice.TaxableAmount +
            invoice.TotalTaxAmount;

        invoice.PaidAmount = dto.PaidAmount;

        invoice.BalanceAmount =
            invoice.GrandTotal - invoice.PaidAmount;

        invoice.CurrencyCode =
            dto.CurrencyCode.Trim().ToUpper();

        invoice.Status = dto.Status;

        invoice.Notes = dto.Notes;
        invoice.InvoicePdfUrl = dto.InvoicePdfUrl;

        invoice.UpdatedAt = DateTime.Now;
        invoice.UpdatedBy = currentUserId;

        ValidatePaymentStatus(invoice);

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Tenant invoice updated. InvoiceId: {InvoiceId}",
            invoiceId);

        return MapToResponse(invoice);
    }

    // DELETE (SOFT DELETE)
    public async Task<bool> DeleteAsync(
        int invoiceId,
        string currentUserId)
    {
        var invoice = await _context.TenantInvoices
            .FirstOrDefaultAsync(x =>
                x.InvoiceId == invoiceId &&
                !x.IsDeleted);

        if (invoice == null)
            return false;

        if (invoice.Status == TenantInvoiceStatus.Paid)
        {
            throw new InvalidOperationException(
                "Paid invoices cannot be deleted.");
        }

        invoice.IsDeleted = true;

        invoice.UpdatedAt = DateTime.Now;
        invoice.UpdatedBy = currentUserId;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Tenant invoice deleted. InvoiceId: {InvoiceId}",
            invoiceId);

        return true;
    }

    // AUTO-GENERATE INVOICE NUMBER
    private static string GenerateInvoiceNumber()
    {
        return $"INV-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
    }

    // VALIDATION
    private static void ValidateData(
        DateTime billingPeriodStart,
        DateTime billingPeriodEnd,
        decimal subTotal,
        decimal discountAmount,
        decimal cgstAmount,
        decimal sgstAmount,
        decimal igstAmount,
        decimal paidAmount,
        TenantInvoiceStatus status)
    {
        if (billingPeriodEnd < billingPeriodStart)
        {
            throw new ArgumentException(
                "Billing period end must be greater than or equal to start.");
        }

        if (subTotal < 0 ||
            discountAmount < 0 ||
            cgstAmount < 0 ||
            sgstAmount < 0 ||
            igstAmount < 0 ||
            paidAmount < 0)
        {
            throw new ArgumentException(
                "Invoice amounts cannot be negative.");
        }

        if (discountAmount > subTotal)
        {
            throw new ArgumentException(
                "Discount amount cannot be greater than subtotal.");
        }

        if (!Enum.IsDefined(typeof(TenantInvoiceStatus), status))
        {
            throw new ArgumentException(
                "Invalid invoice status.");
        }

        decimal grandTotal =
            (subTotal - discountAmount) +
            cgstAmount +
            sgstAmount +
            igstAmount;

        if (paidAmount > grandTotal)
        {
            throw new ArgumentException(
                "Paid amount cannot be greater than grand total.");
        }
    }

    // PAYMENT STATUS VALIDATION
    private static void ValidatePaymentStatus(
        TenantInvoice invoice)
    {
        if (invoice.Status == TenantInvoiceStatus.Paid &&
            invoice.BalanceAmount != 0)
        {
            throw new ArgumentException(
                "Invoice cannot be marked as Paid when balance amount is pending.");
        }

        if (invoice.Status != TenantInvoiceStatus.Paid &&
            invoice.BalanceAmount == 0 &&
            invoice.GrandTotal > 0)
        {
            throw new ArgumentException(
                "Invoice balance is zero. Status must be Paid.");
        }
    }

    // ENTITY TO RESPONSE DTO
    private static TenantInvoiceResponseDto MapToResponse(
        TenantInvoice invoice)
    {
        return new TenantInvoiceResponseDto
        {
            InvoiceId = invoice.InvoiceId,

            TenantId = invoice.TenantId,
            SubscriptionId = invoice.SubscriptionId,

            InvoiceNumber = invoice.InvoiceNumber,

            BillingPeriodStart = invoice.BillingPeriodStart,
            BillingPeriodEnd = invoice.BillingPeriodEnd,

            InvoiceDate = invoice.InvoiceDate,
            DueDate = invoice.DueDate,

            SubTotal = invoice.SubTotal,
            DiscountAmount = invoice.DiscountAmount,
            TaxableAmount = invoice.TaxableAmount,

            CGSTAmount = invoice.CGSTAmount,
            SGSTAmount = invoice.SGSTAmount,
            IGSTAmount = invoice.IGSTAmount,

            TotalTaxAmount = invoice.TotalTaxAmount,
            GrandTotal = invoice.GrandTotal,

            PaidAmount = invoice.PaidAmount,
            BalanceAmount = invoice.BalanceAmount,

            CurrencyCode = invoice.CurrencyCode,

            Status = invoice.Status,

            Notes = invoice.Notes,
            InvoicePdfUrl = invoice.InvoicePdfUrl,

            CreatedAt = invoice.CreatedAt,
            CreatedBy = invoice.CreatedBy,

            UpdatedAt = invoice.UpdatedAt,
            UpdatedBy = invoice.UpdatedBy
        };
    }
}
