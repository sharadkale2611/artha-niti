using ArthaNiti.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Application.Interfaces
{
    public interface IGSTReturnService
    {
        Task<List<GSTReturnResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<GSTReturnResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<GSTReturnResponseDto> CreateAsync(
            GSTReturnCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<GSTReturnResponseDto?> UpdateAsync(
            int id,
            GSTReturnUpdateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default);
    }
}
