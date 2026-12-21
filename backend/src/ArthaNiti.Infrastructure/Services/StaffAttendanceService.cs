using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ArthaNiti.Infrastructure.Services;

public sealed class StaffAttendanceService : IStaffAttendanceService
{
    private static readonly TimeSpan IndiaUtcOffset = TimeSpan.FromMinutes(330);

    private readonly ArthaNitiDbContext _context;
    private readonly ILogger<StaffAttendanceService> _logger;

    public StaffAttendanceService(
        ArthaNitiDbContext context,
        ILogger<StaffAttendanceService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<StaffAttendanceResponseDto> CheckInAsync(
        int tenantId,
        string userId)
    {
        try
        {
            var staff = await GetActiveStaffAsync(tenantId, userId);
            var utcNow = DateTime.UtcNow;
            var attendanceDate = DateOnly.FromDateTime(
                utcNow.Add(IndiaUtcOffset));

            var existing = await _context.StaffAttendances
                .FirstOrDefaultAsync(x =>
                    x.TenantId == tenantId &&
                    x.StaffId == staff.StaffId &&
                    x.AttendanceDate == attendanceDate);

            if (existing != null)
            {
                throw new InvalidOperationException(
                    "You have already checked in today.");
            }

            var attendance = new StaffAttendance
            {
                TenantId = tenantId,
                StaffId = staff.StaffId,
                AttendanceDate = attendanceDate,
                CheckInTime = utcNow,
                Status = "Present",
                CreatedAt = utcNow,
                CreatedBy = userId
            };

            _context.StaffAttendances.Add(attendance);
            await _context.SaveChangesAsync();

            return MapToResponse(attendance);
        }
        catch (DbUpdateException ex) when (IsDuplicateKey(ex))
        {
            _logger.LogWarning(
                ex,
                "Concurrent duplicate attendance check-in for user {UserId} in tenant {TenantId}.",
                userId,
                tenantId);
            throw new InvalidOperationException(
                "You have already checked in today.",
                ex);
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            _logger.LogError(
                ex,
                "Failed to check in user {UserId} in tenant {TenantId}.",
                userId,
                tenantId);
            throw;
        }
    }

    public async Task<StaffAttendanceResponseDto> CheckOutAsync(
        int tenantId,
        string userId)
    {
        try
        {
            var staff = await GetActiveStaffAsync(tenantId, userId);
            var utcNow = DateTime.UtcNow;
            var attendanceDate = DateOnly.FromDateTime(
                utcNow.Add(IndiaUtcOffset));

            var updatedRows = await _context.StaffAttendances
                .Where(x =>
                    x.TenantId == tenantId &&
                    x.StaffId == staff.StaffId &&
                    x.AttendanceDate == attendanceDate &&
                    x.CheckOutTime == null)
                .ExecuteUpdateAsync(updates => updates
                    .SetProperty(x => x.CheckOutTime, utcNow)
                    .SetProperty(x => x.UpdatedAt, utcNow)
                    .SetProperty(x => x.UpdatedBy, userId));

            if (updatedRows == 0)
            {
                var existing = await _context.StaffAttendances
                    .AsNoTracking()
                    .AnyAsync(x =>
                        x.TenantId == tenantId &&
                        x.StaffId == staff.StaffId &&
                        x.AttendanceDate == attendanceDate);

                if (!existing)
                {
                    throw new InvalidOperationException(
                        "Check in before checking out.");
                }

                throw new InvalidOperationException(
                    "You have already checked out today.");
            }

            var attendance = await _context.StaffAttendances
                .AsNoTracking()
                .FirstAsync(x =>
                    x.TenantId == tenantId &&
                    x.StaffId == staff.StaffId &&
                    x.AttendanceDate == attendanceDate);

            return MapToResponse(attendance);
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            _logger.LogError(
                ex,
                "Failed to check out user {UserId} in tenant {TenantId}.",
                userId,
                tenantId);
            throw;
        }
    }

    public async Task<StaffAttendanceResponseDto?> GetTodayAsync(
        int tenantId,
        string userId)
    {
        try
        {
            var staff = await GetActiveStaffAsync(tenantId, userId);
            var today = DateOnly.FromDateTime(
                DateTime.UtcNow.Add(IndiaUtcOffset));

            var attendance = await _context.StaffAttendances
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.TenantId == tenantId &&
                    x.StaffId == staff.StaffId &&
                    x.AttendanceDate == today);

            return attendance == null ? null : MapToResponse(attendance);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to retrieve today's attendance for user {UserId} in tenant {TenantId}.",
                userId,
                tenantId);
            throw;
        }
    }

    public async Task<IReadOnlyList<StaffAttendanceResponseDto>> GetHistoryAsync(
        int tenantId,
        string userId,
        DateOnly monthStart)
    {
        try
        {
            var staff = await GetActiveStaffAsync(tenantId, userId);
            var monthEnd = monthStart.AddMonths(1);

            var records = await _context.StaffAttendances
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    x.StaffId == staff.StaffId &&
                    x.AttendanceDate >= monthStart &&
                    x.AttendanceDate < monthEnd)
                .OrderByDescending(x => x.AttendanceDate)
                .ToListAsync();

            return records.Select(MapToResponse).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to retrieve attendance history for user {UserId} in tenant {TenantId}.",
                userId,
                tenantId);
            throw;
        }
    }

    public async Task<StaffAttendanceSummaryDto> GetSummaryAsync(
        int tenantId,
        string userId,
        DateOnly monthStart)
    {
        try
        {
            var staff = await GetActiveStaffAsync(tenantId, userId);
            var monthEnd = monthStart.AddMonths(1);
            var records = _context.StaffAttendances
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    x.StaffId == staff.StaffId &&
                    x.AttendanceDate >= monthStart &&
                    x.AttendanceDate < monthEnd);

            var count = await records.CountAsync();
            var totalWorkingHours = await records
                .SumAsync(x => x.WorkingHours) ?? 0m;

            return new StaffAttendanceSummaryDto
            {
                PresentDays = count,
                AbsentDays = null,
                HalfDays = null,
                TotalWorkingHours = totalWorkingHours
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to retrieve attendance summary for user {UserId} in tenant {TenantId}.",
                userId,
                tenantId);
            throw;
        }
    }

    private async Task<Staff> GetActiveStaffAsync(
        int tenantId,
        string userId)
    {
        var staff = await _context.Staff
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.UserId == userId &&
                x.TenantId == tenantId &&
                x.IsActive &&
                !x.IsDeleted);

        return staff ?? throw new InvalidOperationException(
            "Active staff profile not found.");
    }

    private static StaffAttendanceResponseDto MapToResponse(
        StaffAttendance attendance) => new()
        {
            AttendanceId = attendance.AttendanceId,
            AttendanceDate = attendance.AttendanceDate,
            CheckInTime = DateTime.SpecifyKind(
                attendance.CheckInTime,
                DateTimeKind.Utc),
            CheckOutTime = attendance.CheckOutTime.HasValue
                ? DateTime.SpecifyKind(
                    attendance.CheckOutTime.Value,
                    DateTimeKind.Utc)
                : null,
            WorkingHours = attendance.WorkingHours,
            Status = attendance.Status
        };

    private static bool IsDuplicateKey(DbUpdateException exception)
    {
        for (Exception? current = exception; current != null; current = current.InnerException)
        {
            if (current is SqlException sqlException &&
                (sqlException.Number == 2601 || sqlException.Number == 2627))
            {
                return true;
            }
        }

        return false;
    }
}
