
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ArthaNiti.Application.DTOs;

namespace ArthaNiti.Application.Interfaces
{
    public interface IGSTReturnValidationService
    {
        Task<List<GSTReturnValidationResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<GSTReturnValidationResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<GSTReturnValidationResponseDto> CreateAsync(
            GSTReturnValidationCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<GSTReturnValidationResponseDto?> UpdateAsync(
            int id,
            GSTReturnValidationUpdateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default);
    }
}
