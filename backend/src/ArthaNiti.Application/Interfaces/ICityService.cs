using ArthaNiti.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Application.Interfaces
{
    public interface ICityService
    {
        Task<List<CityResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<CityResponseDto?> GetByIdAsync(
            int cityId,
            CancellationToken cancellationToken = default);

        Task<int> CreateAsync(
            CityCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> UpdateAsync(
            int cityId,
            CityUpdateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            int cityId,
            CancellationToken cancellationToken = default);

        Task<List<CityResponseDto>> GetByStateIdAsync(
            int stateId,
            CancellationToken cancellationToken = default);
    }
}
