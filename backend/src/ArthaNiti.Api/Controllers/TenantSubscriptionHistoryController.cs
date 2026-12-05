using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ArthaNiti.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TenantSubscriptionHistoryController : ControllerBase
    {
        private readonly ITenantSubscriptionHistoryService _service;
        private readonly ILogger<TenantSubscriptionHistoryController> _logger;

        public TenantSubscriptionHistoryController(
            ITenantSubscriptionHistoryService service,
            ILogger<TenantSubscriptionHistoryController> logger)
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

                return Ok(new ApiResponse<IEnumerable<TenantSubscriptionHistoryResponseDto>>
                {
                    Success = true,
                    Message = "Tenant subscription history records retrieved successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<IEnumerable<TenantSubscriptionHistoryResponseDto>>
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
                    "Error retrieving TenantSubscriptionHistory records.");

                return StatusCode(500,
                    new ApiResponse<IEnumerable<TenantSubscriptionHistoryResponseDto>>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while retrieving tenant subscription history records.",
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
                    return BadRequest(new ApiResponse<TenantSubscriptionHistoryResponseDto>
                    {
                        Success = false,
                        Message = "Invalid Tenant Subscription History ID.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "Tenant Subscription History ID must be greater than zero."
                        }
                    });
                }

                var result = await _service.GetByIdAsync(id, cancellationToken);

                if (result == null)
                {
                    return NotFound(new ApiResponse<TenantSubscriptionHistoryResponseDto>
                    {
                        Success = false,
                        Message = "Tenant subscription history record not found.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "No tenant subscription history record exists with the specified ID."
                        }
                    });
                }

                return Ok(new ApiResponse<TenantSubscriptionHistoryResponseDto>
                {
                    Success = true,
                    Message = "Tenant subscription history record retrieved successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<TenantSubscriptionHistoryResponseDto>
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
                    "Error retrieving TenantSubscriptionHistory with ID {Id}.", id);

                return StatusCode(500,
                    new ApiResponse<TenantSubscriptionHistoryResponseDto>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while retrieving tenant subscription history.",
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
            [FromBody] TenantSubscriptionHistoryCreateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest(new ApiResponse<TenantSubscriptionHistoryResponseDto>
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

                    return BadRequest(new ApiResponse<TenantSubscriptionHistoryResponseDto>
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
                    return StatusCode(500,
                        new ApiResponse<TenantSubscriptionHistoryResponseDto>
                        {
                            Success = false,
                            Message = "Unable to create tenant subscription history record.",
                            Data = null,
                            Errors = new List<string>()
                        });
                }

                return StatusCode(201,
                    new ApiResponse<TenantSubscriptionHistoryResponseDto>
                    {
                        Success = true,
                        Message = "Tenant subscription history created successfully.",
                        Data = result,
                        Errors = new List<string>()
                    });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(
                    new ApiResponse<TenantSubscriptionHistoryResponseDto>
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
                    "Error creating TenantSubscriptionHistory.");

                return StatusCode(500,
                    new ApiResponse<TenantSubscriptionHistoryResponseDto>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while creating tenant subscription history.",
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
            [FromBody] TenantSubscriptionHistoryUpdateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(
                        new ApiResponse<TenantSubscriptionHistoryResponseDto>
                        {
                            Success = false,
                            Message = "Invalid Tenant Subscription History ID.",
                            Data = null,
                            Errors = new List<string>
                            {
                                "Tenant Subscription History ID must be greater than zero."
                            }
                        });
                }

                if (dto == null)
                {
                    return BadRequest(
                        new ApiResponse<TenantSubscriptionHistoryResponseDto>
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
                        new ApiResponse<TenantSubscriptionHistoryResponseDto>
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
                        new ApiResponse<TenantSubscriptionHistoryResponseDto>
                        {
                            Success = false,
                            Message = "Tenant subscription history record not found.",
                            Data = null,
                            Errors = new List<string>
                            {
                                "No tenant subscription history record exists with the specified ID."
                            }
                        });
                }

                return Ok(
                    new ApiResponse<TenantSubscriptionHistoryResponseDto>
                    {
                        Success = true,
                        Message = "Tenant subscription history updated successfully.",
                        Data = result,
                        Errors = new List<string>()
                    });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(
                    new ApiResponse<TenantSubscriptionHistoryResponseDto>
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
                    "Error updating TenantSubscriptionHistory with ID {Id}.", id);

                return StatusCode(500,
                    new ApiResponse<TenantSubscriptionHistoryResponseDto>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while updating tenant subscription history.",
                        Data = null,
                        Errors = new List<string>
                        {
                            ex.InnerException?.Message ?? ex.Message
                        }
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
        //                Message = "Invalid Tenant Subscription History ID.",
        //                Data = false,
        //                Errors = new List<string>
        //                {
        //                    "Tenant Subscription History ID must be greater than zero."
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
        //                Message = "Tenant subscription history record not found.",
        //                Data = false,
        //                Errors = new List<string>
        //                {
        //                    "No tenant subscription history record exists with the specified ID."
        //                }
        //            });
        //        }

        //        return Ok(new ApiResponse<bool>
        //        {
        //            Success = true,
        //            Message = "Tenant subscription history status updated successfully.",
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
        //            "Error updating TenantSubscriptionHistory status. ID: {Id}", id);

        //        return StatusCode(500, new ApiResponse<bool>
        //        {
        //            Success = false,
        //            Message = "An unexpected error occurred while updating tenant subscription history status.",
        //            Data = false,
        //            Errors = new List<string>
        //            {
        //                ex.InnerException?.Message ?? ex.Message
        //            }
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
                        Message = "Invalid Tenant Subscription History ID.",
                        Data = false,
                        Errors = new List<string>
                        {
                            "Tenant Subscription History ID must be greater than zero."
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
                        Message = "Tenant subscription history record not found.",
                        Data = false,
                        Errors = new List<string>
                        {
                            "No tenant subscription history record exists with the specified ID."
                        }
                    });
                }

                return Ok(new ApiResponse<bool>
                {
                    Success = true,
                    Message = "Tenant subscription history deleted successfully.",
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
                    "Error deleting TenantSubscriptionHistory with ID {Id}.", id);

                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = "An unexpected error occurred while deleting tenant subscription history.",
                    Data = false,
                    Errors = new List<string>
                    {
                        ex.InnerException?.Message ?? ex.Message
                    }
                });
            }
        }

        // GET BY TENANT SUBSCRIPTION ID
    //    [HttpGet("subscription/{tenantSubscriptionId:int}")]
    //    public async Task<IActionResult> GetByTenantSubscription(
    //        int tenantSubscriptionId,
    //        CancellationToken cancellationToken)
    //    {
    //        try
    //        {
    //            if (tenantSubscriptionId <= 0)
    //            {
    //                return BadRequest(
    //                    new ApiResponse<IEnumerable<TenantSubscriptionHistoryResponseDto>>
    //                    {
    //                        Success = false,
    //                        Message = "Invalid Tenant Subscription ID.",
    //                        Data = null,
    //                        Errors = new List<string>
    //                        {
    //                            "Tenant Subscription ID must be greater than zero."
    //                        }
    //                    });
    //            }

    //            var result = await _service.GetByTenantSubscriptionAsync(
    //                tenantSubscriptionId, cancellationToken);

    //            return Ok(
    //                new ApiResponse<IEnumerable<TenantSubscriptionHistoryResponseDto>>
    //                {
    //                    Success = true,
    //                    Message = "Tenant subscription history retrieved successfully.",
    //                    Data = result,
    //                    Errors = new List<string>()
    //                });
    //        }
    //        catch (UnauthorizedAccessException ex)
    //        {
    //            return Unauthorized(
    //                new ApiResponse<IEnumerable<TenantSubscriptionHistoryResponseDto>>
    //                {
    //                    Success = false,
    //                    Message = ex.Message,
    //                    Data = null,
    //                    Errors = new List<string> { ex.Message }
    //                });
    //        }
    //        catch (Exception ex)
    //        {
    //            _logger.LogError(ex,
    //                "Error retrieving history for TenantSubscriptionId {Id}.",
    //                tenantSubscriptionId);

    //            return StatusCode(500,
    //                new ApiResponse<IEnumerable<TenantSubscriptionHistoryResponseDto>>
    //                {
    //                    Success = false,
    //                    Message = "An unexpected error occurred while retrieving subscription history.",
    //                    Data = null,
    //                    Errors = new List<string>
    //                    {
    //                        ex.InnerException?.Message ?? ex.Message
    //                    }
    //                });
    //        }
    //    }
    }
}
