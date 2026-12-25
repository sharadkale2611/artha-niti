using ArthaNiti.Application.DTOs.GSTReviews;

namespace ArthaNiti.Application.Interfaces;

public interface IGSTReviewService
{
    Task<List<GSTReviewResponseDto>> GetAllAsync(int tenantId);
    Task<GSTReviewResponseDto?> GetByIdAsync(int tenantId, int id);
    Task<GSTReviewResponseDto> CreateAsync(int tenantId, string userId, GSTReviewRequestDto dto);
    Task<GSTReviewResponseDto?> UpdateAsync(int tenantId, int id, string userId, GSTReviewRequestDto dto);
    Task<bool> DeleteAsync(int tenantId, int id, string userId);
}
