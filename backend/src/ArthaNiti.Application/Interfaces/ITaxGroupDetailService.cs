
using ArthaNiti.Application.DTOs;


namespace ArthaNiti.Application.TaxGroupDetails.Interfaces;

public interface ITaxGroupDetailService
{
    Task<IEnumerable<TaxGroupDetailResponseDto>> GetAllAsync(
        int tenantId, int? taxGroupId);

    Task<TaxGroupDetailResponseDto?> GetByIdAsync(
        int id, int tenantId);

    Task<TaxGroupDetailResponseDto> CreateAsync(
        TaxGroupDetailCreateDto dto, int tenantId, string? userId);

    Task<TaxGroupDetailResponseDto?> UpdateAsync(
        int id, TaxGroupDetailUpdateDto dto, int tenantId, string? userId);

    Task<bool> DeleteAsync(int id, int tenantId, string? userId);
}
