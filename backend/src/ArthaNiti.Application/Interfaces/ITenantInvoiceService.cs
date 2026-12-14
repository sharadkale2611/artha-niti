
using ArthaNiti.Application.TenantInvoices.DTOs;

namespace ArthaNiti.Application.TenantInvoices.Interfaces;

public interface ITenantInvoiceService
{
    Task<TenantInvoiceResponseDto> CreateAsync(
        string currentUserId,
        TenantInvoiceCreateDto dto);

    Task<List<TenantInvoiceResponseDto>> GetAllAsync();

    Task<TenantInvoiceResponseDto?> GetByIdAsync(int invoiceId);

    Task<TenantInvoiceResponseDto?> UpdateAsync(
        int invoiceId,
        string currentUserId,
        TenantInvoiceUpdateDto dto);

    Task<bool> DeleteAsync(
        int invoiceId,
        string currentUserId);
}
