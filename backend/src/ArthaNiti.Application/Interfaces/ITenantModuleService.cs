using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ArthaNiti.Application.DTOs;

namespace ArthaNiti.Application.Interfaces
{
    public interface ITenantModuleService
    {
        Task<List<TenantModuleResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<TenantModuleResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<TenantModuleResponseDto> CreateAsync(
            TenantModuleCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<TenantModuleResponseDto> CreateForTenantAsync(
            int tenantId,
            TenantModuleCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> UpdateAsync(
            int id,
            TenantModuleUpdateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> UpdateStatusAsync(
            int id,
            bool isActive,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default);

        // GET MODULES BY TENANT - SUPER ADMIN
        Task<List<TenantModuleResponseDto>> GetByTenantIdAsync(
            int tenantId,
            CancellationToken cancellationToken = default);

        // UPDATE TENANT MODULE STATUS - SUPER ADMIN
        Task<bool> UpdateTenantModuleStatusAsync(
            int tenantId,
            int moduleId,
            bool isActive,
            CancellationToken cancellationToken = default);
    }
}