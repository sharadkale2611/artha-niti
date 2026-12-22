
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ArthaNiti.Application.DTOs.ClientGSTLocations;

namespace ArthaNiti.Application.Interfaces
{
    public interface IClientGSTLocationService
    {
        Task<List<ClientGSTLocationResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<ClientGSTLocationResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<List<ClientGSTLocationResponseDto>> GetByRegistrationIdAsync(
            int registrationId,
            CancellationToken cancellationToken = default);

        Task<ClientGSTLocationResponseDto> CreateAsync(
            ClientGSTLocationCreateDto dto,
            CancellationToken cancellationToken = default);

        Task<ClientGSTLocationResponseDto?> UpdateAsync(
            int id,
            ClientGSTLocationUpdateDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default);
    }
}
