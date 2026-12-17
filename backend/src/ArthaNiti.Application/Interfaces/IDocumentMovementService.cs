using ArthaNiti.Application.DTOs;

namespace ArthaNiti.Application.Interfaces
{
    public interface IDocumentMovementService
    {
        Task<IEnumerable<DocumentMovementResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<DocumentMovementResponseDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken = default);

        Task<IEnumerable<DocumentMovementResponseDto>> GetByDocumentIdAsync(
            long documentId,
            CancellationToken cancellationToken = default);

        Task<DocumentMovementResponseDto> CreateAsync(
            DocumentMovementCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<DocumentMovementResponseDto?> UpdateAsync(
            long id,
            DocumentMovementUpdateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken = default);
    }
}
