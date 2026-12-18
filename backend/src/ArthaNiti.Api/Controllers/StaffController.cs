using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ArthaNiti.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StaffController : ControllerBase
    {
        private readonly IStaffService _service;

        public StaffController(IStaffService service)
        {
            _service = service;
        }

        private string? CurrentUserId =>
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        private int CurrentTenantId
        {
            get
            {
                var tenantClaim = User.FindFirst("TenantId")?.Value
                    ?? User.FindFirst("tenantId")?.Value;

                if (!int.TryParse(tenantClaim, out var tenantId)
                    || tenantId <= 0)
                {
                    throw new UnauthorizedAccessException(
                        "A valid tenant context is required.");
                }

                return tenantId;
            }
        }

        // GET ALL
        // GET: api/Staff
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync(
                CurrentTenantId);

            return Ok(Success(result));
        }

        // GET BY TENANT
        // GET: api/Staff/tenant/1
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpGet("tenant/{tenantId:int}")]
        public async Task<IActionResult> GetByTenantId(
            int tenantId)
        {
            if (tenantId != CurrentTenantId)
                return Forbid();

            var result = await _service.GetByTenantIdAsync(
                tenantId);

            return Ok(Success(result));
        }

        // GET BY ID
        // GET: api/Staff/1
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(
                id,
                CurrentTenantId);

            if (result == null)
                return NotFound(Failure("Staff not found."));

            return Ok(Success(result));
        }

        // GET LOGGED-IN STAFF PROFILE
        // GET: api/Staff/me
        [Authorize(Roles = "STAFF")]
        [HttpGet("me")]
        public async Task<IActionResult> GetMyProfile()
        {
            var userId = CurrentUserId;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized(
                    Failure("Invalid user context."));
            }

            var result = await _service.GetMyProfileAsync(
                userId,
                CurrentTenantId);

            if (result == null)
            {
                return NotFound(
                    Failure("Active staff profile not found."));
            }

            return Ok(
                Success(
                    result,
                    "Staff profile retrieved successfully."));
        }

        // CREATE
        // POST: api/Staff
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] StaffCreateDto dto)
        {
            try
            {
                var result = await _service.CreateAsync(
                    dto,
                    CurrentTenantId,
                    CurrentUserId);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.StaffId },
                    Success(result, "Staff created successfully."));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(Failure(ex.Message));
            }
        }

        // UPDATE
        // PUT: api/Staff/1
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] StaffUpdateDto dto)
        {
            try
            {
                var result = await _service.UpdateAsync(
                    id,
                    dto,
                    CurrentTenantId,
                    CurrentUserId);

                if (result == null)
                    return NotFound(Failure("Staff not found."));

                return Ok(
                    Success(result, "Staff updated successfully."));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(Failure(ex.Message));
            }
        }

        // DELETE
        // DELETE: api/Staff/1
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(
                id,
                CurrentTenantId,
                CurrentUserId);

            if (!result)
                return NotFound(Failure("Staff not found."));

            return Ok(
                Success(result, "Staff deleted successfully."));
        }

        private static ApiResponse<T> Success<T>(
            T data,
            string message = "") => new()
            {
                Success = true,
                Message = message,
                Data = data
            };

        private static ApiResponse<object> Failure(
            string message) => new()
            {
                Success = false,
                Message = message
            };
    }
}