using ArthaNiti.Application.DTOs;

namespace ArthaNiti.Application.Interfaces;

public interface ISubscriptionPlanFeatureService
{
    Task<IEnumerable<SubscriptionPlanFeatureResponseDto>> GetAllAsync();

    Task<IEnumerable<SubscriptionPlanFeatureResponseDto>> GetByPlanIdAsync(int planId);

    Task<SubscriptionPlanFeatureResponseDto?> GetByIdAsync(int id);

    Task<SubscriptionPlanFeatureResponseDto> CreateAsync(
        SubscriptionPlanFeatureCreateDto dto,
        string? createdBy);

    Task<SubscriptionPlanFeatureResponseDto> UpdateAsync(
        int id,
        SubscriptionPlanFeatureUpdateDto dto,
        string? updatedBy);

    Task<bool> DeleteAsync(int id, string? deletedBy);
}