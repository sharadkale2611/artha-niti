using ArthaNiti.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Application.Interfaces
{
    public interface ITenantSubscriptionHistoryService
    {
        Task<List<TenantSubscriptionHistoryResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<TenantSubscriptionHistoryResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<TenantSubscriptionHistoryResponseDto> CreateAsync(
            TenantSubscriptionHistoryCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<TenantSubscriptionHistoryResponseDto?> UpdateAsync(
            int id,
            TenantSubscriptionHistoryUpdateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> UpdateStatusAsync(
            int id,
            bool isActive,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<List<TenantSubscriptionHistoryResponseDto>> GetByTenantSubscriptionAsync(
            int tenantSubscriptionId,
            CancellationToken cancellationToken = default);
    }
}
