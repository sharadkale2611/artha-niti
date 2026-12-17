
using System.IO;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ArthaNiti.Application.DTOs;

namespace ArthaNiti.Application.Interfaces
{
    public interface IDocumentService
    {
        Task<List<DocumentResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<DocumentResponseDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken = default);

        Task<DocumentResponseDto> CreateAsync(
            DocumentCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<DocumentResponseDto?> UpdateAsync(
            long id,
            DocumentUpdateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> UpdateStatusAsync(
            long id,
            bool isActive,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken = default);

        Task<List<DocumentResponseDto>> GetByClientAsync(
            long clientId,
            CancellationToken cancellationToken = default);

        Task<List<DocumentResponseDto>> GetTrashAsync(
            CancellationToken cancellationToken = default);

        Task<DocumentResponseDto?> RestoreAsync(
            long id,
            CancellationToken cancellationToken = default);

        Task<(Stream Content, string FileName)?> GetFileAsync(
            long id,
            CancellationToken cancellationToken = default);

        Task<bool> CanManageTrashAsync(
            CancellationToken cancellationToken = default);
    }
}
