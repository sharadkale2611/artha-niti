
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArthaNiti.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class TenantModuleController : ControllerBase
    {
        private readonly ITenantModuleService _service;
        private readonly ILogger<TenantModuleController> _logger;

        public TenantModuleController(
            ITenantModuleService service,
            ILogger<TenantModuleController> logger)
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

                return Ok(new ApiResponse<IEnumerable<TenantModuleResponseDto>>
                {
                    Success = true,
                    Message = "Modules retrieved successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving TenantModule records.");

                return StatusCode(500,
                    new ApiResponse<IEnumerable<TenantModuleResponseDto>>
                    {
                        Success = false,
                        Message = ex.Message,
                        Data = null,
                        Errors = new List<string>
                        {
                            ex.InnerException?.Message ?? ex.ToString()
                        }
                    });
            }
        }

        // GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(
            int id,
            CancellationToken cancellationToken)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new ApiResponse<TenantModuleResponseDto>
                    {
                        Success = false,
                        Message = "Invalid module ID.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "Module ID must be greater than zero."
                        }
                    });
                }

                var result = await _service.GetByIdAsync(id, cancellationToken);

                if (result == null)
                {
                    return NotFound(new ApiResponse<TenantModuleResponseDto>
                    {
                        Success = false,
                        Message = "Module not found.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "No module exists with the specified ID."
                        }
                    });
                }

                return Ok(new ApiResponse<TenantModuleResponseDto>
                {
                    Success = true,
                    Message = "Module retrieved successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving TenantModule with ID {Id}.", id);

                return StatusCode(500, new ApiResponse<TenantModuleResponseDto>
                {
                    Success = false,
                    Message = "An unexpected error occurred while retrieving the module.",
                    Data = null,
                    Errors = new List<string>()
                });
            }
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] TenantModuleCreateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest(new ApiResponse<TenantModuleResponseDto>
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
                        .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage)
                            ? "A validation error occurred."
                            : e.ErrorMessage)
                        .ToList();

                    return BadRequest(new ApiResponse<TenantModuleResponseDto>
                    {
                        Success = false,
                        Message = "Validation failed.",
                        Data = null,
                        Errors = errors
                    });
                }

                var result = await _service.CreateAsync(dto, cancellationToken);

                if (result == null)
                {
                    return StatusCode(500, new ApiResponse<TenantModuleResponseDto>
                    {
                        Success = false,
                        Message = "Unable to create the module.",
                        Data = null,
                        Errors = new List<string>()
                    });
                }

                return StatusCode(201, new ApiResponse<TenantModuleResponseDto>
                {
                    Success = true,
                    Message = "Module created successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Module creation validation failed.");

                return Conflict(new ApiResponse<TenantModuleResponseDto>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = null,
                    Errors = new List<string> { ex.Message }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating TenantModule.");

                return StatusCode(500, new ApiResponse<TenantModuleResponseDto>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = null,
                    Errors = new List<string>
                       {
                            ex.InnerException?.Message ?? ex.ToString()
                       }
                });
            }
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] TenantModuleUpdateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new ApiResponse<TenantModuleResponseDto>
                    {
                        Success = false,
                        Message = "Invalid module ID.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "Module ID must be greater than zero."
                        }
                    });
                }

                if (dto == null)
                {
                    return BadRequest(new ApiResponse<TenantModuleResponseDto>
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
                        .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage)
                            ? "A validation error occurred."
                            : e.ErrorMessage)
                        .ToList();

                    return BadRequest(new ApiResponse<TenantModuleResponseDto>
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
                    return NotFound(new ApiResponse<TenantModuleResponseDto>
                    {
                        Success = false,
                        Message = "Module not found.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "No module exists with the specified ID."
                        }
                    });
                }

                var result = await _service.GetByIdAsync(id, cancellationToken);

                return Ok(new ApiResponse<TenantModuleResponseDto>
                {
                    Success = true,
                    Message = "Module updated successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Module update validation failed.");

                return Conflict(new ApiResponse<TenantModuleResponseDto>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = null,
                    Errors = new List<string> { ex.Message }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error updating TenantModule with ID {Id}.", id);

                return StatusCode(500, new ApiResponse<TenantModuleResponseDto>
                {
                    Success = false,
                    Message = "An unexpected error occurred while updating the module.",
                    Data = null,
                    Errors = new List<string>()
                });
            }
        }

        //// UPDATE STATUS
        //[HttpPatch("{id}/status")]
        //public async Task<IActionResult> UpdateStatus(
        //    int id,
        //    [FromQuery] bool isActive,
        //    CancellationToken cancellationToken)
        //{
        //    try
        //    {
        //        if (id <= 0)
        //        {
        //            return BadRequest(new ApiResponse<bool>
        //            {
        //                Success = false,
        //                Message = "Invalid module ID.",
        //                Data = false,
        //                Errors = new List<string>
        //                {
        //                    "Module ID must be greater than zero."
        //                }
        //            });
        //        }

        //        var updated = await _service.UpdateStatusAsync(
        //            id, isActive, cancellationToken);

        //        if (!updated)
        //        {
        //            return NotFound(new ApiResponse<bool>
        //            {
        //                Success = false,
        //                Message = "Module not found.",
        //                Data = false,
        //                Errors = new List<string>
        //                {
        //                    "No module exists with the specified ID."
        //                }
        //            });
        //        }

        //        return Ok(new ApiResponse<bool>
        //        {
        //            Success = true,
        //            Message = "Module status updated successfully.",
        //            Data = true,
        //            Errors = new List<string>()
        //        });
        //    }
        //    catch (NotSupportedException ex)
        //    {
        //        return BadRequest(new ApiResponse<bool>
        //        {
        //            Success = false,
        //            Message = ex.Message,
        //            Data = false,
        //            Errors = new List<string> { ex.Message }
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex,
        //            "Error updating TenantModule status. ModuleId: {Id}", id);

        //        return StatusCode(500, new ApiResponse<bool>
        //        {
        //            Success = false,
        //            Message = "An unexpected error occurred while updating module status.",
        //            Data = false,
        //            Errors = new List<string>()
        //        });
        //    }
        //}

        // DELETE - SOFT DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(
            int id,
            CancellationToken cancellationToken)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Invalid module ID.",
                        Data = false,
                        Errors = new List<string>
                        {
                            "Module ID must be greater than zero."
                        }
                    });
                }

                var deleted = await _service.DeleteAsync(
                    id, cancellationToken);

                if (!deleted)
                {
                    return NotFound(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Module not found.",
                        Data = false,
                        Errors = new List<string>
                        {
                            "No module exists with the specified ID."
                        }
                    });
                }

                return Ok(new ApiResponse<bool>
                {
                    Success = true,
                    Message = "Module deleted successfully.",
                    Data = true,
                    Errors = new List<string>()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error deleting TenantModule with ID {Id}.", id);

                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = "An unexpected error occurred while deleting the module.",
                    Data = false,
                    Errors = new List<string>()
                });
            }
        }
        // GET MODULES BY TENANT ID - SUPER ADMIN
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
                        new ApiResponse<IEnumerable<TenantModuleResponseDto>>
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
                    tenantId,
                    cancellationToken);

                return Ok(
                    new ApiResponse<IEnumerable<TenantModuleResponseDto>>
                    {
                        Success = true,
                        Message = "Tenant modules retrieved successfully.",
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
                _logger.LogError(
                    ex,
                    "Error retrieving modules for TenantId {TenantId}.",
                    tenantId);

                return StatusCode(500,
                    new ApiResponse<IEnumerable<TenantModuleResponseDto>>
                    {
                        Success = false,
                        Message = "Unable to retrieve tenant modules.",
                        Data = null,
                        Errors = new List<string>()
                    });
            }
        }
        // UPDATE TENANT MODULE STATUS - SUPER ADMIN
        [HttpPatch("tenant/{tenantId:int}/{moduleId:int}/status")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> UpdateTenantModuleStatus(
            int tenantId,
            int moduleId,
            [FromQuery] bool? isActive,
            CancellationToken cancellationToken)
        {
            try
            {
                if (tenantId <= 0 || moduleId <= 0 || !isActive.HasValue)
                {
                    return BadRequest(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Invalid request.",
                        Data = false,
                        Errors = new List<string>
                {
                    "Valid tenant ID, module ID and isActive are required."
                }
                    });
                }

                var updated = await _service.UpdateTenantModuleStatusAsync(
                    tenantId,
                    moduleId,
                    isActive.Value,
                    cancellationToken);

                if (!updated)
                {
                    return NotFound(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Module not found for the selected tenant.",
                        Data = false,
                        Errors = new List<string>()
                    });
                }

                return Ok(new ApiResponse<bool>
                {
                    Success = true,
                    Message = "Tenant module status updated successfully.",
                    Data = true,
                    Errors = new List<string>()
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error updating module {ModuleId} for tenant {TenantId}.",
                    moduleId,
                    tenantId);

                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Unable to update tenant module status.",
                    Data = false,
                    Errors = new List<string>()
                });
            }
        }
    }
}
