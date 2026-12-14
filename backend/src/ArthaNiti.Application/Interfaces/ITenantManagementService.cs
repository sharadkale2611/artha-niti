
using ArthaNiti.Application.DTOs.Tenants;

namespace ArthaNiti.Application.Interfaces;

public interface ITenantManagementService
{
    Task<List<TenantManagementDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<TenantManagementDto?> GetByIdAsync(
        int tenantId,
        CancellationToken cancellationToken = default);
}
