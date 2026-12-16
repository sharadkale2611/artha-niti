using ArthaNiti.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Application.Interfaces
{
    public interface IDocumentChecklistService
    {
        Task<IEnumerable<DocumentChecklistResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<DocumentChecklistResponseDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken = default);

        Task<DocumentChecklistResponseDto> CreateAsync(
            DocumentChecklistCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<DocumentChecklistResponseDto?> UpdateAsync(
            long id,
            DocumentChecklistUpdateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken = default);

        Task<IEnumerable<DocumentChecklistResponseDto>> GetByClientIdAsync(
            long clientId,
            CancellationToken cancellationToken = default);

        Task<IEnumerable<DocumentChecklistResponseDto>> GetByServiceIdAsync(
            long serviceId,
            CancellationToken cancellationToken = default);
    }
}
