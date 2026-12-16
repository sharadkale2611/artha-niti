
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.DTOs.Client;

namespace ArthaNiti.Application.Interfaces
{
    public interface IClientService
    {
        Task<List<ClientStageDto>> GetStagesAsync(long tenantId);
        Task<List<ClientGroupDto>> GetGroupsAsync(long tenantId);
        Task<List<ClientAssignedUserDto>> GetAssignedUsersAsync(long tenantId);
        // All Clients with filters
        Task<List<ResponseClientDto>> GetAllAsync(
            long tenantId,
            string? search,
            long? stageId,
            long? assignedTo,
            int? month,
            int? year,
            DateTime? fromDate,
            DateTime? toDate);

        // My Clients
        Task<List<ResponseClientDto>> GetMyClientsAsync(
            long tenantId,
            string userId);

        // Awaiting Sign-Off
        Task<List<ResponseClientDto>> GetAwaitingSignOffAsync(
            long tenantId);

        // Get Client By Id
        Task<ResponseClientDto?> GetByIdAsync(
            long id,
            long tenantId);

        Task<ClientWorkflowDto?> GetWorkflowAsync(
            long clientId,
            long tenantId);

        Task<ClientWorkflowDto?> VerifyAsync(
            long clientId,
            long tenantId,
            string? note,
            string? userId);

        Task<ClientWorkflowDto?> ApproveAsync(
            long clientId,
            long tenantId,
            string? note,
            string? userId);

        Task<ClientWorkflowDto?> RejectAsync(
            long clientId,
            long tenantId,
            string stepCode,
            string note,
            string? userId);

        Task<ClientWorkflowDto?> ReopenAsync(
            long clientId,
            long tenantId,
            string stepCode,
            string? userId);

        // Create Client
        Task<ResponseClientDto> CreateAsync(
            ClientCreateDto dto,
            long tenantId,
            string? userId);

        // Update Client
        Task<ResponseClientDto?> UpdateAsync(
            long id,
            ClientUpdateDto dto,
            long tenantId,
            string? userId);

        // Delete Client (Soft Delete)
        Task<bool> DeleteAsync(
            long id,
            long tenantId,
            string? userId);

        // Sign Off Client
        Task<bool> SignOffAsync(
            long clientId,
            long tenantId,
            string? userId);
    }
}
