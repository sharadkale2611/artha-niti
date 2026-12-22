
using ArthaNiti.Application.DTOs.ClientGSTLocations;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ArthaNiti.Api.Controllers
{
    [Authorize(Roles = "Admin")]

    [Route("api/[controller]")]
    [ApiController]
    public class ClientGSTLocationsController : ControllerBase
    {
        private readonly IClientGSTLocationService _service;
        private readonly ILogger<ClientGSTLocationsController> _logger;

        public ClientGSTLocationsController(
            IClientGSTLocationService service,
            ILogger<ClientGSTLocationsController> logger)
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

                return Ok(new
                {
                    success = true,
                    message = "GST Locations retrieved successfully.",
                    data = result,
                    errors = (string[]?)null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving GST Locations.");

                return StatusCode(500, new
                {
                    success = false,
                    message = "Failed to retrieve GST Locations.",
                    data = (object?)null,
                    errors = new[] { ex.Message }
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
                var result = await _service.GetByIdAsync(
                    id, cancellationToken);

                if (result == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "GST Location not found.",
                        data = (object?)null,
                        errors = (string[]?)null
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "GST Location retrieved successfully.",
                    data = result,
                    errors = (string[]?)null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error retrieving GST Location {Id}.",
                    id);

                return StatusCode(500, new
                {
                    success = false,
                    message = "Failed to retrieve GST Location.",
                    data = (object?)null,
                    errors = new[] { ex.Message }
                });
            }
        }

        // GET BY GST REGISTRATION ID
        [HttpGet("by-registration/{registrationId:int}")]
        public async Task<IActionResult> GetByRegistrationId(
            int registrationId,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.GetByRegistrationIdAsync(
                    registrationId, cancellationToken);

                return Ok(new
                {
                    success = true,
                    message = "GST Locations retrieved successfully.",
                    data = result,
                    errors = (string[]?)null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error retrieving GST Locations for Registration {RegistrationId}.",
                    registrationId);

                return StatusCode(500, new
                {
                    success = false,
                    message = "Failed to retrieve GST Locations.",
                    data = (object?)null,
                    errors = new[] { ex.Message }
                });
            }
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] ClientGSTLocationCreateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.CreateAsync(
                    dto, cancellationToken);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.GSTLocationId },
                    new
                    {
                        success = true,
                        message = "GST Location created successfully.",
                        data = result,
                        errors = (string[]?)null
                    });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message,
                    data = (object?)null,
                    errors = new[] { ex.Message }
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    success = false,
                    message = ex.Message,
                    data = (object?)null,
                    errors = new[] { ex.Message }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error creating GST Location.");

                return StatusCode(500, new
                {
                    success = false,
                    message = "Failed to create GST Location.",
                    data = (object?)null,
                    errors = new[] { ex.Message }
                });
            }
        }

        // UPDATE
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] ClientGSTLocationUpdateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.UpdateAsync(
                    id, dto, cancellationToken);

                if (result == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "GST Location not found.",
                        data = (object?)null,
                        errors = (string[]?)null
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "GST Location updated successfully.",
                    data = result,
                    errors = (string[]?)null
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message,
                    data = (object?)null,
                    errors = new[] { ex.Message }
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    success = false,
                    message = ex.Message,
                    data = (object?)null,
                    errors = new[] { ex.Message }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error updating GST Location {Id}.",
                    id);

                return StatusCode(500, new
                {
                    success = false,
                    message = "Failed to update GST Location.",
                    data = (object?)null,
                    errors = new[] { ex.Message }
                });
            }
        }

        // SOFT DELETE
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.DeleteAsync(
                    id, cancellationToken);

                if (!result)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "GST Location not found.",
                        data = (object?)null,
                        errors = (string[]?)null
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "GST Location deleted successfully.",
                    data = result,
                    errors = (string[]?)null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error deleting GST Location {Id}.",
                    id);

                return StatusCode(500, new
                {
                    success = false,
                    message = "Failed to delete GST Location.",
                    data = (object?)null,
                    errors = new[] { ex.Message }
                });
            }
        }
    }
}
