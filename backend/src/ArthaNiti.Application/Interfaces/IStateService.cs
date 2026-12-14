using ArthaNiti.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Application.Interfaces
{
    public interface IStateService
    {
        Task<List<StateResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<StateResponseDto?> GetByIdAsync(
            int stateId,
            CancellationToken cancellationToken = default);

        Task<int> CreateAsync(
            StateCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> UpdateAsync(
            int stateId,
            StateUpdateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            int stateId,
            CancellationToken cancellationToken = default);

        Task<List<StateResponseDto>> GetActiveAsync(
            CancellationToken cancellationToken = default);
    }
}
