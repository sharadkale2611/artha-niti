using ArthaNiti.Application.PaymentAttempts.DTOs;
using ArthaNiti.Application.PaymentAttempts.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Domain.Enums;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ArthaNiti.Infrastructure.Services;

public class TenantPaymentAttemptsService : ITenantPaymentAttemptsService
{
    private readonly ArthaNitiDbContext _context;

    public TenantPaymentAttemptsService(ArthaNitiDbContext context)
    {
        _context = context;
    }

    // GET ALL
    public async Task<IEnumerable<TenantPaymentAttemptsResponseDto>> GetAllAsync(
        int tenantId,
        int? invoiceId)
    {
        var query = _context.TenantPaymentAttempts
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                !x.IsDeleted);

        if (invoiceId.HasValue)
        {
            query = query.Where(x => x.InvoiceId == invoiceId.Value);
        }

        var attempts = await query
            .OrderByDescending(x => x.AttemptDate)
            .ToListAsync();

        return attempts.Select(MapResponse).ToList();
    }

    // GET BY ID
    public async Task<TenantPaymentAttemptsResponseDto?> GetByIdAsync(
        int tenantId,
        int paymentAttemptId)
    {
        var attempt = await _context.TenantPaymentAttempts
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.PaymentAttemptId == paymentAttemptId &&
                !x.IsDeleted);

        return attempt == null ? null : MapResponse(attempt);
    }

    // CREATE
    public async Task<TenantPaymentAttemptsResponseDto> CreateAsync(
        int tenantId,
        string userId,
        TenantPaymentAttemptsCreateDto dto)
    {
        Validate(dto.Amount, dto.Status);

        if (string.IsNullOrWhiteSpace(dto.PaymentGateway))
        {
            throw new InvalidOperationException(
                "Payment gateway is required.");
        }

        // Verify invoice belongs to current tenant.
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

        // If PaymentId is supplied, verify payment belongs to
        // the same tenant and same invoice.
        if (dto.PaymentId.HasValue)
        {
            var paymentExists = await _context.TenantPayments
                .AnyAsync(x =>
                    x.PaymentId == dto.PaymentId.Value &&
                    x.TenantId == tenantId &&
                    x.InvoiceId == dto.InvoiceId &&
                    !x.IsDeleted);

            if (!paymentExists)
            {
                throw new InvalidOperationException(
                    "Payment not found for this tenant and invoice.");
            }
        }

        // AttemptNumber is generated automatically per invoice.
        var lastAttemptNumber = await _context.TenantPaymentAttempts
            .Where(x =>
                x.TenantId == tenantId &&
                x.InvoiceId == dto.InvoiceId)
            .Select(x => (int?)x.AttemptNumber)
            .MaxAsync();

        var nextAttemptNumber = (lastAttemptNumber ?? 0) + 1;

        var attempt = new TenantPaymentAttempt
        {
            TenantId = tenantId,
            InvoiceId = dto.InvoiceId,
            PaymentId = dto.PaymentId,

            AttemptNumber = nextAttemptNumber,

            PaymentGateway = dto.PaymentGateway.Trim(),

            GatewayOrderId = dto.GatewayOrderId,
            TransactionId = dto.TransactionId,

            Amount = dto.Amount,
            PaymentMethod = dto.PaymentMethod,

            AttemptDate = dto.AttemptDate ?? DateTime.Now,

            Status = dto.Status,

            FailureCode = dto.FailureCode,
            FailureMessage = dto.FailureMessage,

            NextRetryAt = dto.NextRetryAt,
            IsRetryable = dto.IsRetryable,

            GatewayResponse = dto.GatewayResponse,

            IsDeleted = false,

            CreatedAt = DateTime.Now,
            CreatedBy = userId
        };

        _context.TenantPaymentAttempts.Add(attempt);

        await _context.SaveChangesAsync();

        return MapResponse(attempt);
    }

    // UPDATE
    public async Task<TenantPaymentAttemptsResponseDto?> UpdateAsync(
        int tenantId,
        int paymentAttemptId,
        string userId,
        TenantPaymentAttemptsUpdateDto dto)
    {
        Validate(dto.Amount, dto.Status);

        if (string.IsNullOrWhiteSpace(dto.PaymentGateway))
        {
            throw new InvalidOperationException(
                "Payment gateway is required.");
        }

        var attempt = await _context.TenantPaymentAttempts
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.PaymentAttemptId == paymentAttemptId &&
                !x.IsDeleted);

        if (attempt == null)
            return null;

        // Verify PaymentId if supplied.
        if (dto.PaymentId.HasValue)
        {
            var paymentExists = await _context.TenantPayments
                .AnyAsync(x =>
                    x.PaymentId == dto.PaymentId.Value &&
                    x.TenantId == tenantId &&
                    x.InvoiceId == attempt.InvoiceId &&
                    !x.IsDeleted);

            if (!paymentExists)
            {
                throw new InvalidOperationException(
                    "Payment not found for this tenant and invoice.");
            }
        }

        attempt.PaymentId = dto.PaymentId;

        attempt.PaymentGateway = dto.PaymentGateway.Trim();

        attempt.GatewayOrderId = dto.GatewayOrderId;
        attempt.TransactionId = dto.TransactionId;

        attempt.Amount = dto.Amount;
        attempt.PaymentMethod = dto.PaymentMethod;

        attempt.AttemptDate = dto.AttemptDate ?? attempt.AttemptDate;

        attempt.Status = dto.Status;

        attempt.FailureCode = dto.FailureCode;
        attempt.FailureMessage = dto.FailureMessage;

        attempt.NextRetryAt = dto.NextRetryAt;
        attempt.IsRetryable = dto.IsRetryable;

        attempt.GatewayResponse = dto.GatewayResponse;

        attempt.UpdatedAt = DateTime.Now;
        attempt.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        return MapResponse(attempt);
    }

    // DELETE - SOFT DELETE
    public async Task<bool> DeleteAsync(
        int tenantId,
        int paymentAttemptId,
        string userId)
    {
        var attempt = await _context.TenantPaymentAttempts
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.PaymentAttemptId == paymentAttemptId &&
                !x.IsDeleted);

        if (attempt == null)
            return false;

        attempt.IsDeleted = true;
        attempt.UpdatedAt = DateTime.Now;
        attempt.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        return true;
    }

    // VALIDATION
    private static void Validate(
        decimal amount,
        PaymentStatus status)
    {
        if (amount <= 0)
        {
            throw new InvalidOperationException(
                "Amount must be greater than zero.");
        }

        if (status != PaymentStatus.Pending &&
            status != PaymentStatus.Success &&
            status != PaymentStatus.Failed)
        {
            throw new InvalidOperationException(
                "Invalid attempt status. Allowed: Pending, Success, Failed.");
        }
    }

    // MAPPING
    private static TenantPaymentAttemptsResponseDto MapResponse(
        TenantPaymentAttempt attempt)
    {
        return new TenantPaymentAttemptsResponseDto
        {
            PaymentAttemptId = attempt.PaymentAttemptId,

            TenantId = attempt.TenantId,
            InvoiceId = attempt.InvoiceId,
            PaymentId = attempt.PaymentId,

            AttemptNumber = attempt.AttemptNumber,

            PaymentGateway = attempt.PaymentGateway,

            GatewayOrderId = attempt.GatewayOrderId,
            TransactionId = attempt.TransactionId,

            Amount = attempt.Amount,
            PaymentMethod = attempt.PaymentMethod,

            AttemptDate = attempt.AttemptDate,

            Status = attempt.Status,

            FailureCode = attempt.FailureCode,
            FailureMessage = attempt.FailureMessage,

            NextRetryAt = attempt.NextRetryAt,
            IsRetryable = attempt.IsRetryable,

            GatewayResponse = attempt.GatewayResponse,

            CreatedAt = attempt.CreatedAt,
            CreatedBy = attempt.CreatedBy,

            UpdatedAt = attempt.UpdatedAt,
            UpdatedBy = attempt.UpdatedBy
        };
    }
}