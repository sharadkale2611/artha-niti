using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Security.Claims;

namespace ArthaNiti.Api.Controllers;

[Authorize(Roles = "STAFF")]
[ApiController]
[Route("api/[controller]")]
public sealed class StaffAttendanceController : ControllerBase
{
    private readonly IStaffAttendanceService _service;
    private readonly ILogger<StaffAttendanceController> _logger;

    public StaffAttendanceController(
        IStaffAttendanceService service,
        ILogger<StaffAttendanceController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpPost("check-in")]
    public async Task<IActionResult> CheckIn(
        [FromBody] StaffAttendanceCreateDto request)
    {
        try
        {
            var result = await _service.CheckInAsync(
                GetTenantId(),
                GetUserId());

            return Ok(Success(result, "Checked in successfully."));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(Failure(ex.Message));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(Failure(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Staff attendance check-in failed.");
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                Failure("Unable to check in."));
        }
    }

    [HttpPost("check-out")]
    public async Task<IActionResult> CheckOut(
        [FromBody] StaffAttendanceUpdateDto request)
    {
        try
        {
            var result = await _service.CheckOutAsync(
                GetTenantId(),
                GetUserId());

            return Ok(Success(result, "Checked out successfully."));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(Failure(ex.Message));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(Failure(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Staff attendance check-out failed.");
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                Failure("Unable to check out."));
        }
    }

    [HttpGet("today")]
    public async Task<IActionResult> GetToday()
    {
        try
        {
            var result = await _service.GetTodayAsync(
                GetTenantId(),
                GetUserId());

            return Ok(Success(result, "Today's attendance retrieved."));
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(Failure(ex.Message));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(Failure(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Today's staff attendance retrieval failed.");
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                Failure("Unable to retrieve today's attendance."));
        }
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetHistory([FromQuery] string? month)
    {
        if (!TryParseMonth(month, out var monthStart))
        {
            return BadRequest(
                Failure("Month must be in YYYY-MM format."));
        }

        try
        {
            var result = await _service.GetHistoryAsync(
                GetTenantId(),
                GetUserId(),
                monthStart);

            return Ok(Success(result, "Attendance history retrieved."));
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(Failure(ex.Message));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(Failure(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Staff attendance history retrieval failed.");
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                Failure("Unable to retrieve attendance history."));
        }
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary([FromQuery] string? month)
    {
        if (!TryParseMonth(month, out var monthStart))
        {
            return BadRequest(
                Failure("Month must be in YYYY-MM format."));
        }

        try
        {
            var result = await _service.GetSummaryAsync(
                GetTenantId(),
                GetUserId(),
                monthStart);

            return Ok(Success(result, "Attendance summary retrieved."));
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(Failure(ex.Message));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(Failure(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Staff attendance summary retrieval failed.");
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                Failure("Unable to retrieve attendance summary."));
        }
    }

    private string GetUserId()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new UnauthorizedAccessException("Invalid user context.");
        }

        return userId;
    }

    private int GetTenantId()
    {
        var tenantClaim = User.FindFirst("TenantId")?.Value
            ?? User.FindFirst("tenantId")?.Value;
        if (!int.TryParse(tenantClaim, out var tenantId) || tenantId <= 0)
        {
            throw new UnauthorizedAccessException(
                "A valid tenant context is required.");
        }

        return tenantId;
    }

    private static bool TryParseMonth(
        string? month,
        out DateOnly monthStart)
    {
        monthStart = default;
        return month is { Length: 7 } &&
            DateOnly.TryParseExact(
                month + "-01",
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out monthStart) &&
            !(monthStart.Year == 9999 && monthStart.Month == 12);
    }

    private static ApiResponse<T> Success<T>(
        T data,
        string message) => new()
        {
            Success = true,
            Message = message,
            Data = data
        };

    private static ApiResponse<object> Failure(string message) => new()
    {
        Success = false,
        Message = message
    };
}
