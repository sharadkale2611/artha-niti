using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.DTOs.GSTTransactions;

namespace ArthaNiti.Application.Interfaces
{
    public interface IGSTTransactionService
    {
        Task<List<GSTTransactionResponseDto>> GetAllAsync(
            int tenantId);

        Task<GSTTransactionResponseDto?> GetByIdAsync(
            int tenantId,
            int id);

        Task<GSTTransactionResponseDto> CreateAsync(
            int tenantId,
            GSTTransactionCreateDto dto,
            string userId);

        Task<GSTTransactionResponseDto?> UpdateAsync(
            int tenantId,
            int id,
            GSTTransactionUpdateDto dto,
            string userId);

        Task<bool> DeleteAsync(
            int tenantId,
            int id,
            string userId);
    }
}