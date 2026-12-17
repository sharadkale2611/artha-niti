using ArthaNiti.Application.DTOs;

namespace ArthaNiti.Application.Interfaces
{
    public interface IDocumentRequestService
    {
        Task<IEnumerable<DocumentRequestResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<DocumentRequestResponseDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken = default);

        Task<IEnumerable<DocumentRequestResponseDto>> GetByClientIdAsync(
            long clientId,
            CancellationToken cancellationToken = default);

        Task<IEnumerable<DocumentRequestResponseDto>> GetByChecklistIdAsync(
            long checklistId,
            CancellationToken cancellationToken = default);

        Task<DocumentRequestResponseDto> CreateAsync(
            DocumentRequestCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<DocumentRequestResponseDto?> UpdateAsync(
            long id,
            DocumentRequestUpdateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken = default);
    }
}
