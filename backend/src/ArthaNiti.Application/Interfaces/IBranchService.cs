
using ArthaNiti.Application.Branches.DTOs;

namespace ArthaNiti.Application.Branches.Interfaces;

public interface IBranchService
{
    Task<BranchResponseDto> CreateAsync(
        int tenantId,
        string currentUserId,
        BranchCreateDto dto);

    Task<List<BranchResponseDto>> GetAllAsync(int tenantId);

    Task<BranchResponseDto?> GetByIdAsync(
        int branchId,
        int tenantId);

    Task<BranchResponseDto?> UpdateAsync(
        int branchId,
        int tenantId,
        string currentUserId,
        BranchUpdateDto dto);

    Task<bool> DeleteAsync(
        int branchId,
        int tenantId,
        string currentUserId);
}
