
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ArthaNiti.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GSTReturnValidationController : ControllerBase
    {
        private readonly IGSTReturnValidationService _gstReturnValidationService;
        private readonly ILogger<GSTReturnValidationController> _logger;

        public GSTReturnValidationController(
            IGSTReturnValidationService gstReturnValidationService,
            ILogger<GSTReturnValidationController> logger)
        {
            _gstReturnValidationService = gstReturnValidationService;
            _logger = logger;
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _gstReturnValidationService.GetAllAsync(
                    cancellationToken);

                return Ok(new
                {
                    Success = true,
                    Message = "GST Return Validations retrieved successfully.",
                    Data = result
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new
                {
                    Success = false,
                    Message = "Unauthorized."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error retrieving GST Return Validations.");

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while retrieving GST Return Validations."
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
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Invalid GST Return Validation ID."
                    });

                var result = await _gstReturnValidationService.GetByIdAsync(
                    id,
                    cancellationToken);

                if (result == null)
                    return NotFound(new
                    {
                        Success = false,
                        Message = "GST Return Validation not found."
                    });

                return Ok(new
                {
                    Success = true,
                    Message = "GST Return Validation retrieved successfully.",
                    Data = result
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new
                {
                    Success = false,
                    Message = "Unauthorized."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error retrieving GST Return Validation {Id}.",
                    id);

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while retrieving GST Return Validation."
                });
            }
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] GSTReturnValidationCreateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                if (dto == null)
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Invalid GST Return Validation request."
                    });

                if (!ModelState.IsValid)
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Validation failed.",
                        Errors = ModelState
                    });

                var result = await _gstReturnValidationService.CreateAsync(
                    dto,
                    cancellationToken);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.GSTReturnValidationId },
                    new
                    {
                        Success = true,
                        Message = "GST Return Validation created successfully.",
                        Data = result
                    });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new
                {
                    Success = false,
                    Message = "Unauthorized."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error creating GST Return Validation.");

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while creating GST Return Validation."
                });
            }
        }

        // UPDATE
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] GSTReturnValidationUpdateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Invalid GST Return Validation ID."
                    });

                if (dto == null)
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Invalid request."
                    });

                if (!ModelState.IsValid)
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Validation failed.",
                        Errors = ModelState
                    });

                var result = await _gstReturnValidationService.UpdateAsync(
                    id,
                    dto,
                    cancellationToken);

                if (result == null)
                    return NotFound(new
                    {
                        Success = false,
                        Message = "GST Return Validation not found."
                    });

                return Ok(new
                {
                    Success = true,
                    Message = "GST Return Validation updated successfully.",
                    Data = result
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new
                {
                    Success = false,
                    Message = "Unauthorized."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error updating GST Return Validation {Id}.",
                    id);

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while updating GST Return Validation."
                });
            }
        }

        // DELETE / SOFT DELETE
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id,
            CancellationToken cancellationToken)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Invalid GST Return Validation ID."
                    });

                var result = await _gstReturnValidationService.DeleteAsync(
                    id,
                    cancellationToken);

                if (!result)
                    return NotFound(new
                    {
                        Success = false,
                        Message = "GST Return Validation not found."
                    });

                return Ok(new
                {
                    Success = true,
                    Message = "GST Return Validation deleted successfully."
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new
                {
                    Success = false,
                    Message = "Unauthorized."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error deleting GST Return Validation {Id}.",
                    id);

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while deleting GST Return Validation."
                });
            }
        }
    }
}
