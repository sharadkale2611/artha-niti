
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ArthaNiti.Application.DTOs;

namespace ArthaNiti.Application.Interfaces
{
    public interface IGSTImportService
    {
        Task<List<GSTImportResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<GSTImportResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<GSTImportResponseDto> CreateAsync(
            GSTImportCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<GSTImportResponseDto?> UpdateAsync(
            int id,
            GSTImportUpdateDto dto,
            CancellationToken cancellationToken = default);


        Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<List<GSTImportResponseDto>> GetByClientAsync(
            int clientId,
            CancellationToken cancellationToken = default);

        Task<(Stream Content, string FileName)?> GetFileAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<string?> GetDataAsync(
            int id,
            CancellationToken cancellationToken = default);
    }
}
