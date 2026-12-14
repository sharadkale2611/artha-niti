
using ArthaNiti.Application.InvoiceItems.DTOs;

namespace ArthaNiti.Application.InvoiceItems.Interfaces;

public interface ITenantInvoiceItemService
{
    Task<IEnumerable<TenantInvoiceItemResponseDto>> GetAllAsync(
        int? tenantId, int? invoiceId);

    Task<TenantInvoiceItemResponseDto?> GetByIdAsync(int id);

    Task<IEnumerable<TenantInvoiceItemResponseDto>> GetByInvoiceIdAsync(
        int invoiceId);

    Task<TenantInvoiceItemResponseDto> CreateAsync(
        CreateTenantInvoiceItemDto dto, string? userId);

    Task<bool> UpdateAsync(
        int id, UpdateTenantInvoiceItemDto dto, string? userId);

    Task<bool> DeleteAsync(int id, string? userId);
}
