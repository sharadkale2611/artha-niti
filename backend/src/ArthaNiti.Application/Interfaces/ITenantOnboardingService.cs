using ArthaNiti.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Application.Interfaces
{
    public interface ITenantOnboardingService
    {
        Task<int> CreateAsync(
            TenantOnboardingCreateDto dto,
            CancellationToken cancellationToken = default);
    }
}
