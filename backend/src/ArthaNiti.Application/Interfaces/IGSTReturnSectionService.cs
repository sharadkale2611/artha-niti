using ArthaNiti.Application.DTOs.GSTReturnSections;

namespace ArthaNiti.Application.Interfaces
{
    public interface IGSTReturnSectionService
    {
        Task<List<GSTReturnSectionResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<GSTReturnSectionResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<GSTReturnSectionResponseDto> CreateAsync(
            GSTReturnSectionCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<GSTReturnSectionResponseDto> UpdateAsync(
            int id,
            GSTReturnSectionUpdateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default);
    }
}