
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ArthaNiti.Api.Controllers
{
    [Authorize(Roles = "SuperAdmin,Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class TenantUser_RolesController : ControllerBase
    {
        private readonly ITenantUser_RolesService _service;
        private readonly ILogger<TenantUser_RolesController> _logger;

        public TenantUser_RolesController(
            ITenantUser_RolesService service,
            ILogger<TenantUser_RolesController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.GetAllAsync(cancellationToken);

                return Ok(new ApiResponse<IEnumerable<TenantUser_RolesResponseDto>>
                {
                    Success = true,
                    Message = "Tenant user roles retrieved successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving TenantUser_Roles records.");

                return StatusCode(500,
                    new ApiResponse<IEnumerable<TenantUser_RolesResponseDto>>
                    {
                        Success = false,
                        Message = "Unable to retrieve tenant user roles.",
                        Data = null,
                        Errors = new List<string>
                        {
                            ex.InnerException?.Message ?? ex.Message
                        }
                    });
            }
        }

        // GET BY ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(
            int id,
            CancellationToken cancellationToken)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(
                        new ApiResponse<TenantUser_RolesResponseDto>
                        {
                            Success = false,
                            Message = "Invalid tenant user role ID.",
                            Data = null,
                            Errors = new List<string>
                            {
                                "TenantUserRoleId must be greater than zero."
                            }
                        });
                }

                var result = await _service.GetByIdAsync(
                    id, cancellationToken);

                if (result == null)
                {
                    return NotFound(
                        new ApiResponse<TenantUser_RolesResponseDto>
                        {
                            Success = false,
                            Message = "Tenant user role not found.",
                            Data = null,
                            Errors = new List<string>
                            {
                                "No assignment exists with the specified ID."
                            }
                        });
                }

                return Ok(
                    new ApiResponse<TenantUser_RolesResponseDto>
                    {
                        Success = true,
                        Message = "Tenant user role retrieved successfully.",
                        Data = result,
                        Errors = new List<string>()
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving TenantUserRole with ID {Id}.", id);

                return StatusCode(500,
                    new ApiResponse<TenantUser_RolesResponseDto>
                    {
                        Success = false,
                        Message = "Unable to retrieve tenant user role.",
                        Data = null,
                        Errors = new List<string>()
                    });
            }
        }

        // CREATE - ASSIGN ROLE TO TENANT USER
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] TenantUser_RolesCreateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest(
                        new ApiResponse<TenantUser_RolesResponseDto>
                        {
                            Success = false,
                            Message = "Invalid request.",
                            Data = null,
                            Errors = new List<string>
                            {
                                "Request body cannot be null."
                            }
                        });
                }

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    return BadRequest(
                        new ApiResponse<TenantUser_RolesResponseDto>
                        {
                            Success = false,
                            Message = "Validation failed.",
                            Data = null,
                            Errors = errors
                        });
                }

                var result = await _service.CreateAsync(
                    dto, cancellationToken);

                return StatusCode(201,
                    new ApiResponse<TenantUser_RolesResponseDto>
                    {
                        Success = true,
                        Message = "Role assigned to tenant user successfully.",
                        Data = result,
                        Errors = new List<string>()
                    });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "Tenant user role assignment validation failed.");

                return Conflict(
                    new ApiResponse<TenantUser_RolesResponseDto>
                    {
                        Success = false,
                        Message = ex.Message,
                        Data = null,
                        Errors = new List<string> { ex.Message }
                    });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(
                    new ApiResponse<TenantUser_RolesResponseDto>
                    {
                        Success = false,
                        Message = ex.Message,
                        Data = null,
                        Errors = new List<string> { ex.Message }
                    });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(
                    new ApiResponse<TenantUser_RolesResponseDto>
                    {
                        Success = false,
                        Message = "Unauthorized tenant access.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "Valid tenant and user claims are required."
                        }
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error assigning role to tenant user.");

                return StatusCode(500,
                    new ApiResponse<TenantUser_RolesResponseDto>
                    {
                        Success = false,
                        Message = "Unable to assign role to tenant user.",
                        Data = null,
                        Errors = new List<string>
                        {
                            ex.InnerException?.Message ?? ex.Message
                        }
                    });
            }
        }

        // UPDATE
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] TenantUser_RolesUpdateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(
                        new ApiResponse<TenantUser_RolesResponseDto>
                        {
                            Success = false,
                            Message = "Invalid tenant user role ID.",
                            Data = null,
                            Errors = new List<string>
                            {
                                "TenantUserRoleId must be greater than zero."
                            }
                        });
                }

                if (dto == null)
                {
                    return BadRequest(
                        new ApiResponse<TenantUser_RolesResponseDto>
                        {
                            Success = false,
                            Message = "Invalid request.",
                            Data = null,
                            Errors = new List<string>
                            {
                                "Request body cannot be null."
                            }
                        });
                }

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    return BadRequest(
                        new ApiResponse<TenantUser_RolesResponseDto>
                        {
                            Success = false,
                            Message = "Validation failed.",
                            Data = null,
                            Errors = errors
                        });
                }

                var updated = await _service.UpdateAsync(
                    id, dto, cancellationToken);

                if (!updated)
                {
                    return NotFound(
                        new ApiResponse<TenantUser_RolesResponseDto>
                        {
                            Success = false,
                            Message = "Tenant user role not found.",
                            Data = null,
                            Errors = new List<string>()
                        });
                }

                var result = await _service.GetByIdAsync(
                    id, cancellationToken);

                return Ok(
                    new ApiResponse<TenantUser_RolesResponseDto>
                    {
                        Success = true,
                        Message = "Tenant user role updated successfully.",
                        Data = result,
                        Errors = new List<string>()
                    });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(
                    new ApiResponse<TenantUser_RolesResponseDto>
                    {
                        Success = false,
                        Message = ex.Message,
                        Data = null,
                        Errors = new List<string> { ex.Message }
                    });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(
                    new ApiResponse<TenantUser_RolesResponseDto>
                    {
                        Success = false,
                        Message = ex.Message,
                        Data = null,
                        Errors = new List<string> { ex.Message }
                    });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error updating TenantUserRole with ID {Id}.", id);

                return StatusCode(500,
                    new ApiResponse<TenantUser_RolesResponseDto>
                    {
                        Success = false,
                        Message = "Unable to update tenant user role.",
                        Data = null,
                        Errors = new List<string>()
                    });
            }
        }

        // UPDATE STATUS
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            [FromQuery] bool? isActive,
            CancellationToken cancellationToken)
        {
            try
            {
                if (id <= 0 || !isActive.HasValue)
                {
                    return BadRequest(
                        new ApiResponse<bool>
                        {
                            Success = false,
                            Message = "Invalid request.",
                            Data = false,
                            Errors = new List<string>
                            {
                                "Valid ID and isActive are required."
                            }
                        });
                }

                var updated = await _service.UpdateStatusAsync(
                    id, isActive.Value, cancellationToken);

                if (!updated)
                {
                    return NotFound(
                        new ApiResponse<bool>
                        {
                            Success = false,
                            Message = "Tenant user role not found.",
                            Data = false,
                            Errors = new List<string>()
                        });
                }

                return Ok(
                    new ApiResponse<bool>
                    {
                        Success = true,
                        Message = "Tenant user role status updated successfully.",
                        Data = true,
                        Errors = new List<string>()
                    });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error updating tenant user role status. ID: {Id}", id);

                return StatusCode(500,
                    new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Unable to update tenant user role status.",
                        Data = false,
                        Errors = new List<string>()
                    });
            }
        }

        // DELETE - SOFT DELETE
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id,
            CancellationToken cancellationToken)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(
                        new ApiResponse<bool>
                        {
                            Success = false,
                            Message = "Invalid tenant user role ID.",
                            Data = false,
                            Errors = new List<string>
                            {
                                "ID must be greater than zero."
                            }
                        });
                }

                var deleted = await _service.DeleteAsync(
                    id, cancellationToken);

                if (!deleted)
                {
                    return NotFound(
                        new ApiResponse<bool>
                        {
                            Success = false,
                            Message = "Tenant user role not found.",
                            Data = false,
                            Errors = new List<string>()
                        });
                }

                return Ok(
                    new ApiResponse<bool>
                    {
                        Success = true,
                        Message = "Tenant user role deleted successfully.",
                        Data = true,
                        Errors = new List<string>()
                    });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error deleting TenantUserRole with ID {Id}.", id);

                return StatusCode(500,
                    new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Unable to delete tenant user role.",
                        Data = false,
                        Errors = new List<string>()
                    });
            }
        }

        // GET USER ROLES BY TENANT ID - SUPER ADMIN
        [HttpGet("tenant/{tenantId:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> GetByTenantId(
            int tenantId,
            CancellationToken cancellationToken)
        {
            try
            {
                if (tenantId <= 0)
                {
                    return BadRequest(
                        new ApiResponse<IEnumerable<TenantUser_RolesResponseDto>>
                        {
                            Success = false,
                            Message = "Invalid tenant ID.",
                            Data = null,
                            Errors = new List<string>
                            {
                                "Tenant ID must be greater than zero."
                            }
                        });
                }

                var result = await _service.GetByTenantIdAsync(
                    tenantId, cancellationToken);

                return Ok(
                    new ApiResponse<IEnumerable<TenantUser_RolesResponseDto>>
                    {
                        Success = true,
                        Message = "Tenant user roles retrieved successfully.",
                        Data = result,
                        Errors = new List<string>()
                    });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving user roles for TenantId {TenantId}.",
                    tenantId);

                return StatusCode(500,
                    new ApiResponse<IEnumerable<TenantUser_RolesResponseDto>>
                    {
                        Success = false,
                        Message = "Unable to retrieve tenant user roles.",
                        Data = null,
                        Errors = new List<string>()
                    });
            }
        }
    }
}
