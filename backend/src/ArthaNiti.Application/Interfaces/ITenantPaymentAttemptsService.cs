using ArthaNiti.Application.PaymentAttempts.DTOs;

namespace ArthaNiti.Application.PaymentAttempts.Interfaces;

public interface ITenantPaymentAttemptsService
{
    Task<IEnumerable<TenantPaymentAttemptsResponseDto>> GetAllAsync(
        int tenantId,
        int? invoiceId);

    Task<TenantPaymentAttemptsResponseDto?> GetByIdAsync(
        int tenantId,
        int paymentAttemptId);

    Task<TenantPaymentAttemptsResponseDto> CreateAsync(
        int tenantId,
        string userId,
        TenantPaymentAttemptsCreateDto dto);

    Task<TenantPaymentAttemptsResponseDto?> UpdateAsync(
        int tenantId,
        int paymentAttemptId,
        string userId,
        TenantPaymentAttemptsUpdateDto dto);

    Task<bool> DeleteAsync(
        int tenantId,
        int paymentAttemptId,
        string userId);
}