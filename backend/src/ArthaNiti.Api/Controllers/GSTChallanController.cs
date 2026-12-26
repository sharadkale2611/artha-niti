
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.DTOs.GSTChallan;
using ArthaNiti.Application.Interfaces;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
    [Authorize]
    public class GSTChallansController : ControllerBase
    {
        private readonly IGSTChallanService _gstChallanService;
        private readonly ILogger<GSTChallansController> _logger;

        public GSTChallansController(
            IGSTChallanService gstChallanService,
            ILogger<GSTChallansController> logger)
        {
            _gstChallanService = gstChallanService;
            _logger = logger;
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _gstChallanService.GetAllAsync(
                    cancellationToken);

                return Ok(new ApiResponse<IEnumerable<GSTChallanResponseDto>>
                {
                    Success = true,
                    Message = "GST Challans retrieved successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(ErrorResponse<IEnumerable<GSTChallanResponseDto>>(
                    "Unauthorized."));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving GST Challans.");

                return StatusCode(500,
                    ErrorResponse<IEnumerable<GSTChallanResponseDto>>(
                        "An error occurred while retrieving GST Challans."));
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
                    return BadRequest(
                        ErrorResponse<GSTChallanResponseDto>(
                            "GST Challan ID must be greater than zero."));

                var result = await _gstChallanService.GetByIdAsync(
                    id, cancellationToken);

                if (result == null)
                    return NotFound(
                        ErrorResponse<GSTChallanResponseDto>(
                            "GST Challan not found."));

                return Ok(new ApiResponse<GSTChallanResponseDto>
                {
                    Success = true,
                    Message = "GST Challan retrieved successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(
                    ErrorResponse<GSTChallanResponseDto>("Unauthorized."));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving GST Challan ID {Id}.", id);

                return StatusCode(500,
                    ErrorResponse<GSTChallanResponseDto>(
                        "An error occurred while retrieving GST Challan."));
            }
        }

        // CREATE
        [HttpPost]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(11 * 1024 * 1024)]
        public async Task<IActionResult> Create(
            [FromForm] GSTChallanCreateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                if (dto == null)
                    return BadRequest(
                        ErrorResponse<GSTChallanResponseDto>(
                            "Please provide GST Challan details."));

                if (!ModelState.IsValid)
                {
                    var errors = ModelState
                        .SelectMany(x => x.Value!.Errors)
                        .Select(x => string.IsNullOrWhiteSpace(x.ErrorMessage)
                            ? "A validation error occurred."
                            : x.ErrorMessage)
                        .ToList();

                    return BadRequest(new ApiResponse<GSTChallanResponseDto>
                    {
                        Success = false,
                        Message = "Validation failed.",
                        Data = null,
                        Errors = errors
                    });
                }

                var result = await _gstChallanService.CreateAsync(
                    dto, cancellationToken);

                return StatusCode(201,
                    new ApiResponse<GSTChallanResponseDto>
                    {
                        Success = true,
                        Message = "GST Challan created successfully.",
                        Data = result,
                        Errors = new List<string>()
                    });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "GST Challan validation failed.");

                return BadRequest(
                    ErrorResponse<GSTChallanResponseDto>(ex.Message));
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex,
                    "Unauthorized GST Challan creation.");

                return Unauthorized(
                    ErrorResponse<GSTChallanResponseDto>(ex.Message));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex,
                    "Database error while creating GST Challan.");

                return StatusCode(500,
                    new ApiResponse<GSTChallanResponseDto>
                    {
                        Success = false,
                        Message = "Database error while creating GST Challan.",
                        Data = null,
                        Errors = GetExceptionMessages(ex)
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Unexpected error while creating GST Challan.");

                return StatusCode(500,
                    new ApiResponse<GSTChallanResponseDto>
                    {
                        Success = false,
                        Message = "GST Challan creation failed.",
                        Data = null,
                        Errors = GetExceptionMessages(ex)
                    });
            }
        }

        // UPDATE
        [HttpPut("{id:int}")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(11 * 1024 * 1024)]
        public async Task<IActionResult> Update(
            int id,
            [FromForm] GSTChallanUpdateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(
                        ErrorResponse<GSTChallanResponseDto>(
                            "GST Challan ID must be greater than zero."));

                if (dto == null)
                    return BadRequest(
                        ErrorResponse<GSTChallanResponseDto>(
                            "Request body cannot be null."));

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage)
                            ? "A validation error occurred."
                            : e.ErrorMessage)
                        .ToList();

                    return BadRequest(new ApiResponse<GSTChallanResponseDto>
                    {
                        Success = false,
                        Message = "Validation failed.",
                        Data = null,
                        Errors = errors
                    });
                }

                var result = await _gstChallanService.UpdateAsync(
                    id, dto, cancellationToken);

                if (result == null)
                    return NotFound(
                        ErrorResponse<GSTChallanResponseDto>(
                            "GST Challan not found."));

                return Ok(new ApiResponse<GSTChallanResponseDto>
                {
                    Success = true,
                    Message = "GST Challan updated successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(
                    ErrorResponse<GSTChallanResponseDto>(ex.Message));
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(
                    ErrorResponse<GSTChallanResponseDto>(ex.Message));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex,
                    "Database error updating GST Challan ID {Id}.", id);

                return StatusCode(500,
                    new ApiResponse<GSTChallanResponseDto>
                    {
                        Success = false,
                        Message = "Database error while updating GST Challan.",
                        Data = null,
                        Errors = GetExceptionMessages(ex)
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error updating GST Challan ID {Id}.", id);

                return StatusCode(500,
                    new ApiResponse<GSTChallanResponseDto>
                    {
                        Success = false,
                        Message = "GST Challan update failed.",
                        Data = null,
                        Errors = GetExceptionMessages(ex)
                    });
            }
        }

        // DELETE
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id,
            CancellationToken cancellationToken)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(ErrorResponse<bool>(
                        "GST Challan ID must be greater than zero.", false));

                var deleted = await _gstChallanService.DeleteAsync(
                    id, cancellationToken);

                if (!deleted)
                    return NotFound(ErrorResponse<bool>(
                        "GST Challan not found.", false));

                return Ok(new ApiResponse<bool>
                {
                    Success = true,
                    Message = "GST Challan deleted successfully.",
                    Data = true,
                    Errors = new List<string>()
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(ErrorResponse<bool>(
                    "Unauthorized.", false));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error deleting GST Challan ID {Id}.", id);

                return StatusCode(500, ErrorResponse<bool>(
                    "An error occurred while deleting GST Challan.", false));
            }
        }

        // COMMON ERROR RESPONSE
        private static ApiResponse<T> ErrorResponse<T>(
            string message,
            T? data = default)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Data = data,
                Errors = new List<string> { message }
            };
        }

        // COMPLETE EXCEPTION DETAILS
        private static List<string> GetExceptionMessages(Exception ex)
        {
            var messages = new List<string>();
            Exception? current = ex;

            while (current != null)
            {
                messages.Add(
                    $"{current.GetType().Name}: {current.Message}");

                current = current.InnerException;
            }

            return messages;
        }
    }
}