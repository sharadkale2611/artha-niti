
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ArthaNiti.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModulePermissionMatrixController : ControllerBase
    {
        private readonly IModulePermissionMatrixService _service;
        private readonly ILogger<ModulePermissionMatrixController> _logger;

        public ModulePermissionMatrixController(
            IModulePermissionMatrixService service,
            ILogger<ModulePermissionMatrixController> logger)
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

                return Ok(new ApiResponse<IEnumerable<ModulePermissionMatrixResponseDto>>
                {
                    Success = true,
                    Message = "Module permission matrix records retrieved successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving ModulePermissionMatrix records.");

                return StatusCode(500,
                    new ApiResponse<IEnumerable<ModulePermissionMatrixResponseDto>>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while retrieving permission matrix records.",
                        Data = null,
                        Errors = new List<string>
                        {
                            ex.InnerException?.Message ?? ex.Message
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
                    return BadRequest(new ApiResponse<ModulePermissionMatrixResponseDto>
                    {
                        Success = false,
                        Message = "Invalid Matrix ID.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "Matrix ID must be greater than zero."
                        }
                    });
                }

                var result = await _service.GetByIdAsync(
                    id, cancellationToken);

                if (result == null)
                {
                    return NotFound(new ApiResponse<ModulePermissionMatrixResponseDto>
                    {
                        Success = false,
                        Message = "Permission matrix record not found.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "No permission matrix record exists with the specified ID."
                        }
                    });
                }

                return Ok(new ApiResponse<ModulePermissionMatrixResponseDto>
                {
                    Success = true,
                    Message = "Permission matrix record retrieved successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving ModulePermissionMatrix with ID {Id}.", id);

                return StatusCode(500,
                    new ApiResponse<ModulePermissionMatrixResponseDto>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while retrieving the permission matrix record.",
                        Data = null,
                        Errors = new List<string>()
                    });
            }
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] ModulePermissionMatrixCreateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest(new ApiResponse<ModulePermissionMatrixResponseDto>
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

                    return BadRequest(new ApiResponse<ModulePermissionMatrixResponseDto>
                    {
                        Success = false,
                        Message = "Validation failed.",
                        Data = null,
                        Errors = errors
                    });
                }

                var result = await _service.CreateAsync(
                    dto, cancellationToken);

                if (result == null)
                {
                    return StatusCode(500,
                        new ApiResponse<ModulePermissionMatrixResponseDto>
                        {
                            Success = false,
                            Message = "Unable to create permission matrix record.",
                            Data = null,
                            Errors = new List<string>()
                        });
                }

                return StatusCode(201,
                    new ApiResponse<ModulePermissionMatrixResponseDto>
                    {
                        Success = true,
                        Message = "Permission matrix created successfully.",
                        Data = result,
                        Errors = new List<string>()
                    });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "Permission matrix creation validation failed.");

                return Conflict(
                    new ApiResponse<ModulePermissionMatrixResponseDto>
                    {
                        Success = false,
                        Message = ex.Message,
                        Data = null,
                        Errors = new List<string> { ex.Message }
                    });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(
                    new ApiResponse<ModulePermissionMatrixResponseDto>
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
                    "Error creating ModulePermissionMatrix.");

                return StatusCode(500,
                    new ApiResponse<ModulePermissionMatrixResponseDto>
                    {
                        Success = false,
                        Message = ex.Message,
                        Data = null,
                        Errors = new List<string>
                        {
                            ex.InnerException?.Message ?? ex.Message
                        }
                    });
            }
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] ModulePermissionMatrixUpdateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(
                        new ApiResponse<ModulePermissionMatrixResponseDto>
                        {
                            Success = false,
                            Message = "Invalid Matrix ID.",
                            Data = null,
                            Errors = new List<string>
                            {
                                "Matrix ID must be greater than zero."
                            }
                        });
                }

                if (dto == null)
                {
                    return BadRequest(
                        new ApiResponse<ModulePermissionMatrixResponseDto>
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

                    return BadRequest(
                        new ApiResponse<ModulePermissionMatrixResponseDto>
                        {
                            Success = false,
                            Message = "Validation failed.",
                            Data = null,
                            Errors = errors
                        });
                }

                var result = await _service.UpdateAsync(
                    id, dto, cancellationToken);

                if (result == null)
                {
                    return NotFound(
                        new ApiResponse<ModulePermissionMatrixResponseDto>
                        {
                            Success = false,
                            Message = "Permission matrix record not found.",
                            Data = null,
                            Errors = new List<string>
                            {
                                "No permission matrix record exists with the specified ID."
                            }
                        });
                }

                return Ok(
                    new ApiResponse<ModulePermissionMatrixResponseDto>
                    {
                        Success = true,
                        Message = "Permission matrix updated successfully.",
                        Data = result,
                        Errors = new List<string>()
                    });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "Permission matrix update validation failed.");

                return Conflict(
                    new ApiResponse<ModulePermissionMatrixResponseDto>
                    {
                        Success = false,
                        Message = ex.Message,
                        Data = null,
                        Errors = new List<string> { ex.Message }
                    });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(
                    new ApiResponse<ModulePermissionMatrixResponseDto>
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
                    "Error updating ModulePermissionMatrix with ID {Id}.", id);

                return StatusCode(500,
                    new ApiResponse<ModulePermissionMatrixResponseDto>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while updating permission matrix.",
                        Data = null,
                        Errors = new List<string>()
                    });
            }
        }

        // UPDATE STATUS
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
        //                Message = "Invalid Matrix ID.",
        //                Data = false,
        //                Errors = new List<string>
        //                {
        //                    "Matrix ID must be greater than zero."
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
        //                Message = "Permission matrix record not found.",
        //                Data = false,
        //                Errors = new List<string>
        //                {
        //                    "No permission matrix record exists with the specified ID."
        //                }
        //            });
        //        }

        //        return Ok(new ApiResponse<bool>
        //        {
        //            Success = true,
        //            Message = "Permission matrix status updated successfully.",
        //            Data = true,
        //            Errors = new List<string>()
        //        });
        //    }
        //    catch (UnauthorizedAccessException ex)
        //    {
        //        return Unauthorized(new ApiResponse<bool>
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
        //            "Error updating ModulePermissionMatrix status. MatrixId: {Id}",
        //            id);

        //        return StatusCode(500, new ApiResponse<bool>
        //        {
        //            Success = false,
        //            Message = "An unexpected error occurred while updating permission matrix status.",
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
                        Message = "Invalid Matrix ID.",
                        Data = false,
                        Errors = new List<string>
                        {
                            "Matrix ID must be greater than zero."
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
                        Message = "Permission matrix record not found.",
                        Data = false,
                        Errors = new List<string>
                        {
                            "No permission matrix record exists with the specified ID."
                        }
                    });
                }

                return Ok(new ApiResponse<bool>
                {
                    Success = true,
                    Message = "Permission matrix deleted successfully.",
                    Data = true,
                    Errors = new List<string>()
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<bool>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = false,
                    Errors = new List<string> { ex.Message }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error deleting ModulePermissionMatrix with ID {Id}.", id);

                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = "An unexpected error occurred while deleting permission matrix.",
                    Data = false,
                    Errors = new List<string>()
                });
            }
        }
        [HttpGet("role/{roleId:int}")]
        public async Task<IActionResult> GetByRole(
    int roleId,
    CancellationToken cancellationToken)
        {
            var result = await _service.GetByRoleAsync(
                roleId,
                cancellationToken);

            return Ok(new
            {
                success = true,
                message = "Module permissions fetched successfully.",
                data = result
            });
        }
    }
}
