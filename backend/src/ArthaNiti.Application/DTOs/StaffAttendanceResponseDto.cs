namespace ArthaNiti.Application.DTOs;

public sealed class StaffAttendanceResponseDto
{
    public int AttendanceId { get; set; }

    public DateOnly AttendanceDate { get; set; }

    public DateTime CheckInTime { get; set; }

    public DateTime? CheckOutTime { get; set; }

    public decimal? WorkingHours { get; set; }

    public string Status { get; set; } = string.Empty;
}

public sealed class StaffAttendanceSummaryDto
{
    public int PresentDays { get; set; }

    public int? AbsentDays { get; set; }

    public int? HalfDays { get; set; }

    public decimal TotalWorkingHours { get; set; }
}
