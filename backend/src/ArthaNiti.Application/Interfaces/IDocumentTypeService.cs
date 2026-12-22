
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ArthaNiti.Application.DTOs;

namespace ArthaNiti.Application.Interfaces
{
    public interface IDocumentTypeService
    {
        Task<List<DocumentTypeResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<DocumentTypeResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<DocumentTypeResponseDto> CreateAsync(
            DocumentTypeCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<DocumentTypeResponseDto?> UpdateAsync(
            int id,
            DocumentTypeUpdateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> UpdateStatusAsync(
            int id,
            bool isActive,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default);
    }
}
