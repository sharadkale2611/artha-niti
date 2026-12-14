using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Payments.DTOs;
using ArthaNiti.Application.Payments.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Domain.Enums;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ArthaNiti.Infrastructure.Services;

public class TenantPaymentService : ITenantPaymentService
{
    private readonly ArthaNitiDbContext _context;

    public TenantPaymentService(ArthaNitiDbContext context)
    {
        _context = context;
    }

    // GET ALL
    public async Task<IEnumerable<TenantPaymentResponseDto>> GetAllAsync(
        int tenantId)
    {
        var payments = await _context.TenantPayments
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        return payments.Select(MapResponse).ToList();
    }

    // GET BY ID
    public async Task<TenantPaymentResponseDto?> GetByIdAsync(
        int tenantId,
        int paymentId)
    {
        var payment = await _context.TenantPayments
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.PaymentId == paymentId &&
                !x.IsDeleted);

        return payment == null ? null : MapResponse(payment);
    }

    // CREATE
    public async Task<TenantPaymentResponseDto> CreateAsync(
        int tenantId,
        string userId,
        TenantPaymentCreateDto dto)
    {
        ValidatePayment(dto.Amount, dto.Status, dto.CurrencyCode);

        if (string.IsNullOrWhiteSpace(dto.PaymentNumber))
            throw new InvalidOperationException("Payment number is required.");

        if (string.IsNullOrWhiteSpace(dto.PaymentGateway))
            throw new InvalidOperationException("Payment gateway is required.");

        // Check invoice belongs to current tenant.
        var invoiceExists = await _context.TenantInvoices
            .AnyAsync(x =>
                x.InvoiceId == dto.InvoiceId &&
                x.TenantId == tenantId &&
                !x.IsDeleted);

        if (!invoiceExists)
        {
            throw new InvalidOperationException(
                "Invoice not found for this tenant.");
        }

        // Check payment number across all records.
        // Do not exclude soft-deleted records because the SQL unique
        // constraint also applies to soft-deleted records.
        var paymentNumberExists = await _context.TenantPayments
            .AnyAsync(x =>
                x.TenantId == tenantId &&
                x.PaymentNumber == dto.PaymentNumber.Trim());

        if (paymentNumberExists)
        {
            throw new InvalidOperationException(
                "Payment number already exists for this tenant.");
        }

        var payment = new TenantPayment
        {
            TenantId = tenantId,
            InvoiceId = dto.InvoiceId,

            PaymentNumber = dto.PaymentNumber.Trim(),

            TransactionId = dto.TransactionId,
            GatewayOrderId = dto.GatewayOrderId,

            PaymentGateway = dto.PaymentGateway.Trim(),
            PaymentMethod = dto.PaymentMethod,

            PaymentDate = dto.PaymentDate,
            Amount = dto.Amount,

            CurrencyCode = dto.CurrencyCode.Trim().ToUpperInvariant(),
            Status = dto.Status,

            GatewayResponse = dto.GatewayResponse,
            ReferenceNumber = dto.ReferenceNumber,
            Remarks = dto.Remarks,

            IsDeleted = false,

            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };

        _context.TenantPayments.Add(payment);

        await _context.SaveChangesAsync();

        return MapResponse(payment);
    }

    // UPDATE
    public async Task<TenantPaymentResponseDto?> UpdateAsync(
        int tenantId,
        int paymentId,
        string userId,
        TenantPaymentUpdateDto dto)
    {
        ValidatePayment(dto.Amount, dto.Status, dto.CurrencyCode);

        if (string.IsNullOrWhiteSpace(dto.PaymentGateway))
            throw new InvalidOperationException("Payment gateway is required.");

        var payment = await _context.TenantPayments
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.PaymentId == paymentId &&
                !x.IsDeleted);

        if (payment == null)
            return null;

        payment.TransactionId = dto.TransactionId;
        payment.GatewayOrderId = dto.GatewayOrderId;

        payment.PaymentGateway = dto.PaymentGateway.Trim();
        payment.PaymentMethod = dto.PaymentMethod;

        payment.PaymentDate = dto.PaymentDate;
        payment.Amount = dto.Amount;

        payment.CurrencyCode = dto.CurrencyCode.Trim().ToUpperInvariant();
        payment.Status = dto.Status;

        payment.GatewayResponse = dto.GatewayResponse;
        payment.ReferenceNumber = dto.ReferenceNumber;
        payment.Remarks = dto.Remarks;

        payment.UpdatedAt = DateTime.UtcNow;
        payment.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        return MapResponse(payment);
    }

    // DELETE - SOFT DELETE
    public async Task<bool> DeleteAsync(
        int tenantId,
        int paymentId,
        string userId)
    {
        var payment = await _context.TenantPayments
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.PaymentId == paymentId &&
                !x.IsDeleted);

        if (payment == null)
            return false;

        payment.IsDeleted = true;
        payment.UpdatedAt = DateTime.UtcNow;
        payment.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        return true;
    }

    // VALIDATION
    private static void ValidatePayment(
        decimal amount,
        PaymentStatus status,
        string currencyCode)
    {
        if (amount <= 0)
            throw new InvalidOperationException(
                "Payment amount must be greater than zero.");

        if (!Enum.IsDefined(typeof(PaymentStatus), status))
            throw new InvalidOperationException(
                "Invalid payment status.");

        if (string.IsNullOrWhiteSpace(currencyCode) ||
            currencyCode.Trim().Length != 3)
        {
            throw new InvalidOperationException(
                "Currency code must contain exactly 3 characters.");
        }
    }

    // MAPPING
    private static TenantPaymentResponseDto MapResponse(
        TenantPayment payment)
    {
        return new TenantPaymentResponseDto
        {
            PaymentId = payment.PaymentId,
            TenantId = payment.TenantId,
            InvoiceId = payment.InvoiceId,

            PaymentNumber = payment.PaymentNumber,

            TransactionId = payment.TransactionId,
            GatewayOrderId = payment.GatewayOrderId,

            PaymentGateway = payment.PaymentGateway,
            PaymentMethod = payment.PaymentMethod,

            PaymentDate = payment.PaymentDate,
            Amount = payment.Amount,

            CurrencyCode = payment.CurrencyCode,
            Status = payment.Status,

            GatewayResponse = payment.GatewayResponse,
            ReferenceNumber = payment.ReferenceNumber,
            Remarks = payment.Remarks,

            CreatedAt = payment.CreatedAt,
            CreatedBy = payment.CreatedBy,

            UpdatedAt = payment.UpdatedAt,
            UpdatedBy = payment.UpdatedBy
        };
    }
}