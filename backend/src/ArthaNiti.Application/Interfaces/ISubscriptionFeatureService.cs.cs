
using ArthaNiti.Application.DTOs;

namespace ArthaNiti.Application.Interfaces;

public interface ISubscriptionFeatureService
{
    Task<IEnumerable<SubscriptionFeatureResponseDto>> GetAllAsync();

    Task<SubscriptionFeatureResponseDto?> GetByIdAsync(int id);

    Task<SubscriptionFeatureResponseDto> CreateAsync(
        SubscriptionFeatureCreateDto dto,
        string? createdBy);

    Task<SubscriptionFeatureResponseDto?> UpdateAsync(
        int id,
        SubscriptionFeatureUpdateDto dto,
        string? updatedBy);

    Task<bool> DeleteAsync(int id, string? deletedBy);
}
