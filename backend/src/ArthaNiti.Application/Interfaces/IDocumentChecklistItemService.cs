using ArthaNiti.Application.DTOs;

namespace ArthaNiti.Application.Interfaces
{
    public interface IDocumentChecklistItemService
    {
        Task<IEnumerable<DocumentChecklistItemResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<DocumentChecklistItemResponseDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken = default);

        Task<IEnumerable<DocumentChecklistItemResponseDto>>
            GetByChecklistIdAsync(
                long checklistId,
                CancellationToken cancellationToken = default);

        Task<DocumentChecklistItemResponseDto> CreateAsync(
            DocumentChecklistItemCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<DocumentChecklistItemResponseDto?> UpdateAsync(
            long id,
            DocumentChecklistItemUpdateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken = default);
    }
}
