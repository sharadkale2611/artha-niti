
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
    public class PlanModuleMappingController : ControllerBase
    {
        private readonly IPlanModuleMappingService _service;
        private readonly ILogger<PlanModuleMappingController> _logger;

        public PlanModuleMappingController(
            IPlanModuleMappingService service,
            ILogger<PlanModuleMappingController> logger)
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

                return Ok(new ApiResponse<IEnumerable<PlanModuleMappingResponseDto>>
                {
                    Success = true,
                    Message = "Plan module mapping records retrieved successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving PlanModuleMapping records.");

                return StatusCode(500,
                    new ApiResponse<IEnumerable<PlanModuleMappingResponseDto>>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while retrieving plan module mapping records.",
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
                        new ApiResponse<PlanModuleMappingResponseDto>
                        {
                            Success = false,
                            Message = "Invalid Plan Module Mapping ID.",
                            Data = null,
                            Errors = new List<string>
                            {
                                "Plan Module Mapping ID must be greater than zero."
                            }
                        });
                }

                var result = await _service.GetByIdAsync(
                    id, cancellationToken);

                if (result == null)
                {
                    return NotFound(
                        new ApiResponse<PlanModuleMappingResponseDto>
                        {
                            Success = false,
                            Message = "Plan module mapping record not found.",
                            Data = null,
                            Errors = new List<string>
                            {
                                "No plan module mapping record exists with the specified ID."
                            }
                        });
                }

                return Ok(
                    new ApiResponse<PlanModuleMappingResponseDto>
                    {
                        Success = true,
                        Message = "Plan module mapping record retrieved successfully.",
                        Data = result,
                        Errors = new List<string>()
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving PlanModuleMapping with ID {Id}.", id);

                return StatusCode(500,
                    new ApiResponse<PlanModuleMappingResponseDto>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while retrieving the plan module mapping record.",
                        Data = null,
                        Errors = new List<string>
                        {
                            ex.InnerException?.Message ?? ex.Message
                        }
                    });
            }
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] PlanModuleMappingCreateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest(
                        new ApiResponse<PlanModuleMappingResponseDto>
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
                        new ApiResponse<PlanModuleMappingResponseDto>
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
                        new ApiResponse<PlanModuleMappingResponseDto>
                        {
                            Success = false,
                            Message = "Unable to create plan module mapping record.",
                            Data = null,
                            Errors = new List<string>()
                        });
                }

                return StatusCode(201,
                    new ApiResponse<PlanModuleMappingResponseDto>
                    {
                        Success = true,
                        Message = "Plan module mapping created successfully.",
                        Data = result,
                        Errors = new List<string>()
                    });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "Plan module mapping creation validation failed.");

                return Conflict(
                    new ApiResponse<PlanModuleMappingResponseDto>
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
                    new ApiResponse<PlanModuleMappingResponseDto>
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
                    "Error creating PlanModuleMapping.");

                return StatusCode(500,
                    new ApiResponse<PlanModuleMappingResponseDto>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while creating plan module mapping.",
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
            [FromBody] PlanModuleMappingUpdateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(
                        new ApiResponse<PlanModuleMappingResponseDto>
                        {
                            Success = false,
                            Message = "Invalid Plan Module Mapping ID.",
                            Data = null,
                            Errors = new List<string>
                            {
                                "Plan Module Mapping ID must be greater than zero."
                            }
                        });
                }

                if (dto == null)
                {
                    return BadRequest(
                        new ApiResponse<PlanModuleMappingResponseDto>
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
                        new ApiResponse<PlanModuleMappingResponseDto>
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
                        new ApiResponse<PlanModuleMappingResponseDto>
                        {
                            Success = false,
                            Message = "Plan module mapping record not found.",
                            Data = null,
                            Errors = new List<string>
                            {
                                "No plan module mapping record exists with the specified ID."
                            }
                        });
                }

                return Ok(
                    new ApiResponse<PlanModuleMappingResponseDto>
                    {
                        Success = true,
                        Message = "Plan module mapping updated successfully.",
                        Data = result,
                        Errors = new List<string>()
                    });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "Plan module mapping update validation failed.");

                return Conflict(
                    new ApiResponse<PlanModuleMappingResponseDto>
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
                    new ApiResponse<PlanModuleMappingResponseDto>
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
                    "Error updating PlanModuleMapping with ID {Id}.", id);

                return StatusCode(500,
                    new ApiResponse<PlanModuleMappingResponseDto>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while updating plan module mapping.",
                        Data = null,
                        Errors = new List<string>
                        {
                            ex.InnerException?.Message ?? ex.Message
                        }
                    });
            }
        }

        // UPDATE STATUS
        //[HttpPatch("{id:int}/status")]
        //public async Task<IActionResult> UpdateStatus(
        //    int id,
        //    [FromQuery] bool isActive,
        //    CancellationToken cancellationToken)
        //{
        //    try
        //    {
        //        if (id <= 0)
        //        {
        //            return BadRequest(
        //                new ApiResponse<bool>
        //                {
        //                    Success = false,
        //                    Message = "Invalid Plan Module Mapping ID.",
        //                    Data = false,
        //                    Errors = new List<string>
        //                    {
        //                        "Plan Module Mapping ID must be greater than zero."
        //                    }
        //                });
        //        }

        //        var updated = await _service.UpdateStatusAsync(
        //            id, isActive, cancellationToken);

        //        if (!updated)
        //        {
        //            return NotFound(
        //                new ApiResponse<bool>
        //                {
        //                    Success = false,
        //                    Message = "Plan module mapping record not found.",
        //                    Data = false,
        //                    Errors = new List<string>
        //                    {
        //                        "No plan module mapping record exists with the specified ID."
        //                    }
        //                });
        //        }

        //        return Ok(
        //            new ApiResponse<bool>
        //            {
        //                Success = true,
        //                Message = "Plan module mapping status updated successfully.",
        //                Data = true,
        //                Errors = new List<string>()
        //            });
        //    }
        //    catch (UnauthorizedAccessException ex)
        //    {
        //        return Unauthorized(
        //            new ApiResponse<bool>
        //            {
        //                Success = false,
        //                Message = ex.Message,
        //                Data = false,
        //                Errors = new List<string> { ex.Message }
        //            });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex,
        //            "Error updating PlanModuleMapping status. ID: {Id}", id);

        //        return StatusCode(500,
        //            new ApiResponse<bool>
        //            {
        //                Success = false,
        //                Message = "An unexpected error occurred while updating plan module mapping status.",
        //                Data = false,
        //                Errors = new List<string>
        //                {
        //                    ex.InnerException?.Message ?? ex.Message
        //                }
        //            });
        //    }
        //}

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
                            Message = "Invalid Plan Module Mapping ID.",
                            Data = false,
                            Errors = new List<string>
                            {
                                "Plan Module Mapping ID must be greater than zero."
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
                            Message = "Plan module mapping record not found.",
                            Data = false,
                            Errors = new List<string>
                            {
                                "No plan module mapping record exists with the specified ID."
                            }
                        });
                }

                return Ok(
                    new ApiResponse<bool>
                    {
                        Success = true,
                        Message = "Plan module mapping deleted successfully.",
                        Data = true,
                        Errors = new List<string>()
                    });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(
                    new ApiResponse<bool>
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
                    "Error deleting PlanModuleMapping with ID {Id}.", id);

                return StatusCode(500,
                    new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while deleting plan module mapping.",
                        Data = false,
                        Errors = new List<string>
                        {
                            ex.InnerException?.Message ?? ex.Message
                        }
                    });
            }
        }

        // GET BY SUBSCRIPTION PLAN
        //[HttpGet("plan/{subscriptionPlanId:int}")]
        //public async Task<IActionResult> GetByPlan(
        //    int subscriptionPlanId,
        //    CancellationToken cancellationToken)
        //{
        //    try
        //    {
        //        if (subscriptionPlanId <= 0)
        //        {
        //            return BadRequest(
        //                new ApiResponse<IEnumerable<PlanModuleMappingResponseDto>>
        //                {
        //                    Success = false,
        //                    Message = "Invalid Subscription Plan ID.",
        //                    Data = null,
        //                    Errors = new List<string>
        //                    {
        //                        "Subscription Plan ID must be greater than zero."
        //                    }
        //                });
        //        }

        //        var result = await _service.GetByPlanAsync(
        //            subscriptionPlanId,
        //            cancellationToken);

        //        return Ok(
        //            new ApiResponse<IEnumerable<PlanModuleMappingResponseDto>>
        //            {
        //                Success = true,
        //                Message = "Plan module mappings retrieved successfully.",
        //                Data = result,
        //                Errors = new List<string>()
        //            });
        //    }
        //    catch (UnauthorizedAccessException ex)
        //    {
        //        return Unauthorized(
        //            new ApiResponse<IEnumerable<PlanModuleMappingResponseDto>>
        //            {
        //                Success = false,
        //                Message = ex.Message,
        //                Data = null,
        //                Errors = new List<string> { ex.Message }
        //            });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex,
        //            "Error retrieving PlanModuleMapping for SubscriptionPlanId {PlanId}.",
        //            subscriptionPlanId);

        //        return StatusCode(500,
        //            new ApiResponse<IEnumerable<PlanModuleMappingResponseDto>>
        //            {
        //                Success = false,
        //                Message = "An unexpected error occurred while retrieving plan module mappings.",
        //                Data = null,
        //                Errors = new List<string>
        //                {
        //                    ex.InnerException?.Message ?? ex.Message
        //                }
        //            });
        //    }
        //}
    }
}
