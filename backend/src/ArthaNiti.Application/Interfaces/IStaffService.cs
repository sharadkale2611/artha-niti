using ArthaNiti.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Application.Interfaces
{
    public interface IStaffService
    {
        Task<IEnumerable<StaffResponseDto>> GetAllAsync();

        Task<IEnumerable<StaffResponseDto>> GetByTenantIdAsync(int tenantId);

        Task<StaffResponseDto?> GetByIdAsync(int id);

        Task<StaffResponseDto> CreateAsync(
            StaffCreateDto dto,
            string? createdBy);

        Task<StaffResponseDto?> UpdateAsync(
            int id,
            StaffUpdateDto dto,
            string? updatedBy);

        Task<bool> DeleteAsync(int id, string? deletedBy);
    }
}
