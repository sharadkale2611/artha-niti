
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.DTOs.GSTImportLines;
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
    public class GSTImportLinesController : ControllerBase
    {
        private readonly IGSTImportLineService _service;
        private readonly ILogger<GSTImportLinesController> _logger;

        public GSTImportLinesController(
            IGSTImportLineService service,
            ILogger<GSTImportLinesController> logger)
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
                var result = await _service.GetAllAsync(
                    cancellationToken: cancellationToken);

                return Ok(new ApiResponse<IEnumerable<GSTImportLineResponseDto>>
                {
                    Success = true,
                    Message = "GST import lines retrieved successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<IEnumerable<GSTImportLineResponseDto>>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = null,
                    Errors = new List<string> { ex.Message }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving GSTImportLine records.");

                return StatusCode(500,
                    new ApiResponse<IEnumerable<GSTImportLineResponseDto>>
                    {
                        Success = false,
                        Message = "An unexpected error occurred.",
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
                        new ApiResponse<GSTImportLineResponseDto>
                        {
                            Success = false,
                            Message = "Invalid GST Import Line ID.",
                            Data = null,
                            Errors = new List<string>
                            {
                                "GST Import Line ID must be greater than zero."
                            }
                        });
                }

                var result = await _service.GetByIdAsync(
                    id, cancellationToken);

                if (result == null)
                {
                    return NotFound(
                        new ApiResponse<GSTImportLineResponseDto>
                        {
                            Success = false,
                            Message = "GST import line not found.",
                            Data = null,
                            Errors = new List<string>
                            {
                                "No GST import line exists with the specified ID."
                            }
                        });
                }

                return Ok(new ApiResponse<GSTImportLineResponseDto>
                {
                    Success = true,
                    Message = "GST import line retrieved successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(
                    new ApiResponse<GSTImportLineResponseDto>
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
                    "Error retrieving GSTImportLine with ID {Id}.", id);

                return StatusCode(500,
                    new ApiResponse<GSTImportLineResponseDto>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while retrieving GST import line.",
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
            [FromBody] GSTImportLineCreateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest(
                        new ApiResponse<GSTImportLineResponseDto>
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
                        new ApiResponse<GSTImportLineResponseDto>
                        {
                            Success = false,
                            Message = "Validation failed.",
                            Data = null,
                            Errors = errors
                        });
                }

                var result = await _service.CreateAsync(
                    dto, cancellationToken);
                result.RawData = null;

                return StatusCode(201,
                    new ApiResponse<GSTImportLineResponseDto>
                    {
                        Success = true,
                        Message = "GST import line created successfully.",
                        Data = result,
                        Errors = new List<string>()
                    });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "GST import line creation validation failed.");

                return Conflict(
                    new ApiResponse<GSTImportLineResponseDto>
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
                    new ApiResponse<GSTImportLineResponseDto>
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
                    "Error creating GSTImportLine.");

                return StatusCode(500,
                    new ApiResponse<GSTImportLineResponseDto>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while creating GST import line.",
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
            [FromBody] GSTImportLineUpdateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(
                        new ApiResponse<GSTImportLineResponseDto>
                        {
                            Success = false,
                            Message = "Invalid GST Import Line ID.",
                            Data = null,
                            Errors = new List<string>
                            {
                                "GST Import Line ID must be greater than zero."
                            }
                        });
                }

                if (dto == null)
                {
                    return BadRequest(
                        new ApiResponse<GSTImportLineResponseDto>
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
                        new ApiResponse<GSTImportLineResponseDto>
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
                        new ApiResponse<GSTImportLineResponseDto>
                        {
                            Success = false,
                            Message = "GST import line not found.",
                            Data = null,
                            Errors = new List<string>
                            {
                                "No GST import line exists with the specified ID."
                            }
                        });
                }

                result.RawData = null;

                return Ok(new ApiResponse<GSTImportLineResponseDto>
                {
                    Success = true,
                    Message = "GST import line updated successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "GST import line update validation failed.");

                return Conflict(
                    new ApiResponse<GSTImportLineResponseDto>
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
                    new ApiResponse<GSTImportLineResponseDto>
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
                    "Error updating GSTImportLine with ID {Id}.", id);

                return StatusCode(500,
                    new ApiResponse<GSTImportLineResponseDto>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while updating GST import line.",
                        Data = null,
                        Errors = new List<string>
                        {
                            ex.InnerException?.Message ?? ex.Message
                        }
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
                    return BadRequest(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Invalid GST Import Line ID.",
                        Data = false,
                        Errors = new List<string>
                        {
                            "GST Import Line ID must be greater than zero."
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
                        Message = "GST import line not found.",
                        Data = false,
                        Errors = new List<string>
                        {
                            "No GST import line exists with the specified ID."
                        }
                    });
                }

                return Ok(new ApiResponse<bool>
                {
                    Success = true,
                    Message = "GST import line deleted successfully.",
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
                    "Error deleting GSTImportLine with ID {Id}.", id);

                return StatusCode(500,
                    new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while deleting GST import line.",
                        Data = false,
                        Errors = new List<string>
                        {
                            ex.InnerException?.Message ?? ex.Message
                        }
                    });
            }
        }
    }
}
