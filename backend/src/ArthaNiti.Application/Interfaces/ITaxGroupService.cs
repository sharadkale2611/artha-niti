
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ArthaNiti.Application.DTOs;

namespace ArthaNiti.Application.Interfaces
{
    public interface ITaxGroupService
    {
        Task<IEnumerable<TaxGroupResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<TaxGroupResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<TaxGroupResponseDto> CreateAsync(
            TaxGroupCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<TaxGroupResponseDto?> UpdateAsync(
            int id,
            TaxGroupUpdateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default);
    }
}
