using ArthaNiti.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Application.Interfaces
{
    public interface IClientGSTRegistrationService
    {
        Task<ClientGSTRegistrationResponseDto> CreateAsync(
            ClientGSTRegistrationCreateDto dto,
            int tenantId,
            string? userId);

        Task<IEnumerable<ClientGSTRegistrationResponseDto>> GetAllAsync(
            int tenantId);

        Task<ClientGSTRegistrationResponseDto?> GetByIdAsync(
            int id,
            int tenantId);

        Task<ClientGSTRegistrationResponseDto?> UpdateAsync(
            int id,
            ClientGSTRegistrationUpdateDto dto,
            int tenantId,
            string? userId);
        // NEW: Get registrations for selected client
        Task<IEnumerable<ClientGSTRegistrationResponseDto>> GetByClientIdAsync(
            int clientId,
            int tenantId);

        // NEW: Registration summary cards
        Task<GSTRegistrationSummaryDto> GetSummaryAsync(
            int tenantId,
            int? clientId);

        Task<bool> DeleteAsync(
            int id,
            int tenantId,
            string? userId);
    }
}
