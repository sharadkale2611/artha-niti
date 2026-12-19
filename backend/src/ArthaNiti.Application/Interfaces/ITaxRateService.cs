
using ArthaNiti.Application.TaxRates.DTOs;

namespace ArthaNiti.Application.TaxRates.Interfaces;

public interface ITaxRateService
{
    Task<TaxRateResponseDto> CreateAsync(
        int tenantId,
        string currentUserId,
        TaxRateCreateDto dto);

    Task<List<TaxRateResponseDto>> GetAllAsync(
        int tenantId);

    Task<TaxRateResponseDto?> GetByIdAsync(
        int taxRateId,
        int tenantId);

    Task<TaxRateResponseDto?> UpdateAsync(
        int taxRateId,
        int tenantId,
        string currentUserId,
        TaxRateUpdateDto dto);

    Task<bool> DeleteAsync(
        int taxRateId,
        int tenantId,
        string currentUserId);
}
