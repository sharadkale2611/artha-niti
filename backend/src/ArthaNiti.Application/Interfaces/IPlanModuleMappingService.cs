using ArthaNiti.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Application.Interfaces
{
    public interface IPlanModuleMappingService
    {
        Task<List<PlanModuleMappingResponseDto>> GetAllAsync(
           CancellationToken cancellationToken = default);

        Task<PlanModuleMappingResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<PlanModuleMappingResponseDto> CreateAsync(
            PlanModuleMappingCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<PlanModuleMappingResponseDto?> UpdateAsync(
            int id,
            PlanModuleMappingUpdateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> UpdateStatusAsync(
            int id,
            bool isActive,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<List<PlanModuleMappingResponseDto>> GetByPlanAsync(
            int subscriptionPlanId,
            CancellationToken cancellationToken = default);
    }
}
