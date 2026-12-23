
using ArthaNiti.Application.DTOs.GSTImportLines;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ArthaNiti.Application.Interfaces
{
    public interface IGSTImportLineService
    {
        Task<List<GSTImportLineResponseDto>> GetAllAsync(
            
            CancellationToken cancellationToken = default);

        Task<GSTImportLineResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<GSTImportLineResponseDto> CreateAsync(
            GSTImportLineCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<GSTImportLineResponseDto?> UpdateAsync(
            int id,
            GSTImportLineUpdateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default);
    }
}
