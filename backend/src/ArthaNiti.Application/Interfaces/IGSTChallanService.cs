using ArthaNiti.Application.DTOs.GSTChallan;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ArthaNiti.Application.Interfaces
{
    public interface IGSTChallanService
    {
        Task<List<GSTChallanResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<GSTChallanResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<GSTChallanResponseDto> CreateAsync(
            GSTChallanCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<GSTChallanResponseDto?> UpdateAsync(
            int id,
            GSTChallanUpdateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default);
    }
}