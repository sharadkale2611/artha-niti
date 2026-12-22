
using ArthaNiti.Application.DTOs.GSTReturns;

namespace ArthaNiti.Application.Interfaces
{
    public interface IGSTReturnService
    {
        Task<IEnumerable<GSTReturnResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<GSTReturnResponseDto?> GetByIdAsync(
            long id,
            CancellationToken cancellationToken = default);

        Task<GSTReturnResponseDto> CreateAsync(
            GSTReturnCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<GSTReturnResponseDto?> UpdateAsync(
            long id,
            GSTReturnUpdateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            long id,
            CancellationToken cancellationToken = default);
    }
}
