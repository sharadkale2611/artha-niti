
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ArthaNiti.Application.DTOs;

namespace ArthaNiti.Application.Interfaces
{
    public interface IDocumentFolderService
    {
        Task<List<DocumentFolderResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<DocumentFolderResponseDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken = default);

        Task<DocumentFolderResponseDto> CreateAsync(
            DocumentFolderCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<DocumentFolderResponseDto?> UpdateAsync(
            long id,
            DocumentFolderUpdateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> UpdateStatusAsync(
            long id,
            bool isActive,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken = default);

        Task<List<DocumentFolderResponseDto>> GetByClientAsync(
            long clientId,
            CancellationToken cancellationToken = default);
    }
}
