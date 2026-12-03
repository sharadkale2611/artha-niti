using ArthaNiti.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Application.Interfaces
{
    public interface ITenantContactService
    {
        Task<int> CreateAsync(
            int tenantId,
            TenantContactCreateDto dto,
            CancellationToken cancellationToken = default);
    }
}
