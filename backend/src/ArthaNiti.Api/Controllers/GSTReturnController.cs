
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
    public class GSTReturnController : ControllerBase
    {
        private readonly IGSTReturnService _gstReturnService;
        private readonly ILogger<GSTReturnController> _logger;

        public GSTReturnController(
            IGSTReturnService gstReturnService,
            ILogger<GSTReturnController> logger)
        {
            _gstReturnService = gstReturnService;
            _logger = logger;
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _gstReturnService.GetAllAsync(
                    cancellationToken);

                return Ok(new
                {
                    Success = true,
                    Message = "GST Returns retrieved successfully.",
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
                _logger.LogError(ex, "Error retrieving GST Returns.");

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while retrieving GST Returns."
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
                        Message = "Invalid GST Return ID."
                    });

                var result = await _gstReturnService.GetByIdAsync(
                    id,
                    cancellationToken);

                if (result == null)
                    return NotFound(new
                    {
                        Success = false,
                        Message = "GST Return not found."
                    });

                return Ok(new
                {
                    Success = true,
                    Message = "GST Return retrieved successfully.",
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
                    "Error retrieving GST Return {Id}.",
                    id);

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while retrieving GST Return."
                });
            }
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] GSTReturnCreateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                if (dto == null)
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Invalid GST Return request."
                    });

                if (!ModelState.IsValid)
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Validation failed.",
                        Errors = ModelState
                    });

                var result = await _gstReturnService.CreateAsync(
                    dto,
                    cancellationToken);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.GSTReturnId },
                    new
                    {
                        Success = true,
                        Message = "GST Return created successfully.",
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
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = ex.Message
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
                _logger.LogError(ex, "Error creating GST Return.");

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while creating GST Return."
                });
            }
        }

        // UPDATE
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] GSTReturnUpdateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Invalid GST Return ID."
                    });

                if (dto == null)
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Invalid GST Return request."
                    });

                if (!ModelState.IsValid)
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Validation failed.",
                        Errors = ModelState
                    });

                var result = await _gstReturnService.UpdateAsync(
                    id,
                    dto,
                    cancellationToken);

                if (result == null)
                    return NotFound(new
                    {
                        Success = false,
                        Message = "GST Return not found."
                    });

                return Ok(new
                {
                    Success = true,
                    Message = "GST Return updated successfully.",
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
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = ex.Message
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
                    "Error updating GST Return {Id}.",
                    id);

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while updating GST Return."
                });
            }
        }

        // DELETE (SOFT DELETE)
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
                        Message = "Invalid GST Return ID."
                    });

                var result = await _gstReturnService.DeleteAsync(
                    id,
                    cancellationToken);

                if (!result)
                    return NotFound(new
                    {
                        Success = false,
                        Message = "GST Return not found."
                    });

                return Ok(new
                {
                    Success = true,
                    Message = "GST Return deleted successfully."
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
                    "Error deleting GST Return {Id}.",
                    id);

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while deleting GST Return."
                });
            }
        }
    }
}
