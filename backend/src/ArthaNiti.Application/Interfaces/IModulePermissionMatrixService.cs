
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ArthaNiti.Application.DTOs;

namespace ArthaNiti.Application.Interfaces
{
    public interface IModulePermissionMatrixService
    {
        Task<List<ModulePermissionMatrixResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<ModulePermissionMatrixResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<ModulePermissionMatrixResponseDto> CreateAsync(
            ModulePermissionMatrixCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<ModulePermissionMatrixResponseDto?> UpdateAsync(
            int id,
            ModulePermissionMatrixUpdateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> UpdateStatusAsync(
            int id,
            bool isActive,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<List<ModulePermissionMatrixResponseDto>> GetByRoleAsync(
             int roleId,
            CancellationToken cancellationToken = default);
    }
}
