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
            long tenantId,
            string? userId);

        Task<IEnumerable<ClientGSTRegistrationResponseDto>> GetAllAsync(
            long tenantId);

        Task<ClientGSTRegistrationResponseDto?> GetByIdAsync(
            long id,
            long tenantId);

        Task<ClientGSTRegistrationResponseDto?> UpdateAsync(
            long id,
            ClientGSTRegistrationUpdateDto dto,
            long tenantId,
            string? userId);

        Task<bool> DeleteAsync(
            long id,
            long tenantId,
            string? userId);
    }
}
