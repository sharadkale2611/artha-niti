
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ArthaNiti.Application.DTOs;

namespace ArthaNiti.Application.Interfaces
{
    public interface ITenantUser_RolesService
    {
        Task<List<TenantUser_RolesResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<TenantUser_RolesResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<TenantUser_RolesResponseDto> CreateAsync(
            TenantUser_RolesCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<TenantUser_RolesResponseDto> CreateForTenantAsync(
            int tenantId,
            TenantUser_RolesCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> UpdateAsync(
            int id,
            TenantUser_RolesUpdateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> UpdateStatusAsync(
            int id,
            bool isActive,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default);

        // GET USER ROLE ASSIGNMENTS BY TENANT
        Task<List<TenantUser_RolesResponseDto>> GetByTenantIdAsync(
            int tenantId,
            CancellationToken cancellationToken = default);
    }
}
