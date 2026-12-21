using ArthaNiti.Application.DTOs;

namespace ArthaNiti.Application.Interfaces;

public interface IStaffAttendanceService
{
    Task<StaffAttendanceResponseDto> CheckInAsync(
        int tenantId,
        string userId);

    Task<StaffAttendanceResponseDto> CheckOutAsync(
        int tenantId,
        string userId);

    Task<StaffAttendanceResponseDto?> GetTodayAsync(
        int tenantId,
        string userId);

    Task<IReadOnlyList<StaffAttendanceResponseDto>> GetHistoryAsync(
        int tenantId,
        string userId,
        DateOnly monthStart);

    Task<StaffAttendanceSummaryDto> GetSummaryAsync(
        int tenantId,
        string userId,
        DateOnly monthStart);
}
