using ArthaNiti.Application.DTOs;

namespace ArthaNiti.Application.Interfaces;

public interface ITenantSubscriptionService
{
    Task<IEnumerable<TenantSubscriptionResponseDto>> GetAllAsync();

    Task<IEnumerable<TenantSubscriptionResponseDto>> GetByTenantIdAsync(
        int tenantId);

    Task<TenantSubscriptionResponseDto?> GetByIdAsync(int id);

    Task<TenantSubscriptionResponseDto> CreateAsync(
        TenantSubscriptionCreateDto dto,
        string? createdBy);

    Task<TenantSubscriptionResponseDto> UpdateAsync(
        int id,
        TenantSubscriptionUpdateDto dto,
        string? updatedBy);

    Task<bool> DeleteAsync(int id, string? deletedBy);
}