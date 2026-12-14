using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Payments.DTOs;

namespace ArthaNiti.Application.Payments.Interfaces;

public interface ITenantPaymentService
{
    Task<IEnumerable<TenantPaymentResponseDto>> GetAllAsync(int tenantId);

    Task<TenantPaymentResponseDto?> GetByIdAsync(
        int tenantId,
        int paymentId);

    Task<TenantPaymentResponseDto> CreateAsync(
        int tenantId,
        string userId,
        TenantPaymentCreateDto dto);

    Task<TenantPaymentResponseDto?> UpdateAsync(
        int tenantId,

        int paymentId,
        string userId,
        TenantPaymentUpdateDto dto);

    Task<bool> DeleteAsync(
        int tenantId,
        int paymentId,
        string userId);
}