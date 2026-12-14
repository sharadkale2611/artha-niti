
using ArthaNiti.Application.DTOs;

namespace ArthaNiti.Application.Interfaces;

public interface ISubscriptionPlanService
{
    Task<IEnumerable<SubscriptionPlanResponseDto>> GetAllAsync();

    Task<SubscriptionPlanResponseDto?> GetByIdAsync(int id);

    Task<SubscriptionPlanResponseDto> CreateAsync(
        SubscriptionPlanCreateDto dto,
        string? createdBy);

    Task<SubscriptionPlanResponseDto?> UpdateAsync(
        int id,
        SubscriptionPlanUpdateDto dto,
        string? updatedBy);

    Task<bool> DeleteAsync(int id, string? deletedBy);

    Task<IEnumerable<SubscriptionPlanOnboardingDto>>
        GetOnboardingPlansAsync(
            CancellationToken cancellationToken = default);
}
