
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ArthaNiti.Application.DTOs;

namespace ArthaNiti.Application.Interfaces
{
    public interface IFinancialYearService
    {
        Task<List<FinancialYearResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<FinancialYearResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<FinancialYearResponseDto> CreateAsync(
            FinancialYearCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<FinancialYearResponseDto?> UpdateAsync(
            int id,
            FinancialYearUpdateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> UpdateStatusAsync(
            int id,
            bool isActive,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default);
    }
}
