using ArthaNiti.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Application.Interfaces
{
    public interface IStaffService
    {
        Task<IEnumerable<StaffResponseDto>> GetAllAsync(int tenantId);

        Task<IEnumerable<StaffResponseDto>> GetByTenantIdAsync(int tenantId);

        Task<StaffResponseDto?> GetByIdAsync(int id, int tenantId);
        Task<StaffResponseDto?> GetMyProfileAsync(
           string userId,
           int tenantId);
        Task<StaffResponseDto> CreateAsync(
            StaffCreateDto dto,
            int tenantId,
            string? createdBy);

        Task<StaffResponseDto?> UpdateAsync(
            int id,
            StaffUpdateDto dto,
            int tenantId,
            string? updatedBy);

        Task<bool> DeleteAsync(int id, int tenantId, string? deletedBy);
    }
}
