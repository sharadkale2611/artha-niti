using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArthaNiti.Domain.Entities;

[Table("StaffAttendance")]
public class StaffAttendance
{
    [Key]
    public int AttendanceId { get; set; }

    [Required]
    public int TenantId { get; set; }

    [Required]
    public int StaffId { get; set; }

    [Required]
    public DateOnly AttendanceDate { get; set; }

    [Required]
    public DateTime CheckInTime { get; set; }

    public DateTime? CheckOutTime { get; set; }

    public decimal? WorkingHours { get; private set; }

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "Present";

    [Required]
    public DateTime CreatedAt { get; set; }

    [MaxLength(450)]
    public string? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    [MaxLength(450)]
    public string? UpdatedBy { get; set; }
}
