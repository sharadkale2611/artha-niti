using ArthaNiti.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Application.Interfaces
{
        public interface ITenantOnboardingService
        {
            // CREATE
            Task<int> CreateAsync(
                TenantOnboardingCreateDto dto,
                CancellationToken cancellationToken = default);

            // GET ALL
            Task<List<TenantOnboardingResponseDto>> GetAllAsync(
                CancellationToken cancellationToken = default);

            // GET BY TENANT ID
            Task<TenantOnboardingResponseDto?> GetByIdAsync(
                int tenantId,
                CancellationToken cancellationToken = default);

            // UPDATE
            Task<bool> UpdateAsync(
                int tenantId,
                TenantOnboardingUpdateDto dto,
                CancellationToken cancellationToken = default);
        }
    
}
