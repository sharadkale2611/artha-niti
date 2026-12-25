using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using ArthaNiti.Application.DTOs.GSTAttachments;

namespace ArthaNiti.Application.Interfaces
{
    public interface IGSTAttachmentService
    {
        Task<List<GSTAttachmentResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<GSTAttachmentResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<GSTAttachmentResponseDto> CreateAsync(
            GSTAttachmentCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<GSTAttachmentResponseDto?> UpdateAsync(
            int id,
            GSTAttachmentUpdateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<List<GSTAttachmentResponseDto>> GetByClientAsync(
            int clientId,
            CancellationToken cancellationToken = default);

        Task<(Stream Content, string FileName)?> GetFileAsync(
            int id,
            CancellationToken cancellationToken = default);
    }
}