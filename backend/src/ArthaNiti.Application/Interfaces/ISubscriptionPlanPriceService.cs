using ArthaNiti.Application.DTOs;

namespace ArthaNiti.Application.Interfaces;

public interface ISubscriptionPlanPriceService
{
    Task<IEnumerable<SubscriptionPlanPriceResponseDto>> GetAllAsync();

    Task<IEnumerable<SubscriptionPlanPriceResponseDto>> GetByPlanIdAsync(
        int subscriptionPlanId);

    Task<SubscriptionPlanPriceResponseDto?> GetByIdAsync(
        int id);

    Task<SubscriptionPlanPriceResponseDto> CreateAsync(
        SubscriptionPlanPriceCreateDto dto,
        string? createdBy);

    Task<SubscriptionPlanPriceResponseDto> UpdateAsync(
        int id,
        SubscriptionPlanPriceUpdateDto dto,
        string? updatedBy);

    Task<bool> DeleteAsync(
        int id,
        string? deletedBy);
}