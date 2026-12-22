
using System;
using System.Threading;
using System.Threading.Tasks;
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace ArthaNiti.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FinancialYearsController : ControllerBase
    {
        private readonly IFinancialYearService _service;
        private readonly ILogger<FinancialYearsController> _logger;

        public FinancialYearsController(
            IFinancialYearService service,
            ILogger<FinancialYearsController> logger)
        {
            _service = service;
            _logger = logger;
        }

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
                    message = "Financial years retrieved successfully.",
                    data = result,
                    errors = (string[]?)null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving financial years.");

                return StatusCode(500, new
                {
                    success = false,
                    message = "Failed to retrieve financial years.",
                    data = (object?)null,
                    errors = new[] { ex.Message }
                });
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(
            int id,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.GetByIdAsync(id, cancellationToken);

                if (result == null)
                    return NotFound(new
                    {
                        success = false,
                        message = "Financial year not found.",
                        data = (object?)null,
                        errors = (string[]?)null
                    });

                return Ok(new
                {
                    success = true,
                    message = "Financial year retrieved successfully.",
                    data = result,
                    errors = (string[]?)null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving financial year {Id}.", id);

                return StatusCode(500, new
                {
                    success = false,
                    message = "Failed to retrieve financial year.",
                    data = (object?)null,
                    errors = new[] { ex.Message }
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] FinancialYearCreateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.CreateAsync(dto, cancellationToken);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.FinancialYearId },
                    new
                    {
                        success = true,
                        message = "Financial year created successfully.",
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
                _logger.LogError(ex, "Error creating financial year.");

                return StatusCode(500, new
                {
                    success = false,
                    message = "Failed to create financial year.",
                    data = (object?)null,
                    errors = new[] { ex.Message }
                });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] FinancialYearUpdateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.UpdateAsync(id, dto, cancellationToken);

                if (result == null)
                    return NotFound(new
                    {
                        success = false,
                        message = "Financial year not found.",
                        data = (object?)null,
                        errors = (string[]?)null
                    });

                return Ok(new
                {
                    success = true,
                    message = "Financial year updated successfully.",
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
                _logger.LogError(ex, "Error updating financial year {Id}.", id);

                return StatusCode(500, new
                {
                    success = false,
                    message = "Failed to update financial year.",
                    data = (object?)null,
                    errors = new[] { ex.Message }
                });
            }
        }

        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            [FromQuery] bool isActive,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.UpdateStatusAsync(
                    id, isActive, cancellationToken);

                if (!result)
                    return NotFound(new
                    {
                        success = false,
                        message = "Financial year not found.",
                        data = (object?)null,
                        errors = (string[]?)null
                    });

                return Ok(new
                {
                    success = true,
                    message = "Financial year status updated successfully.",
                    data = result,
                    errors = (string[]?)null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating financial year status.");

                return StatusCode(500, new
                {
                    success = false,
                    message = "Failed to update financial year status.",
                    data = (object?)null,
                    errors = new[] { ex.Message }
                });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.DeleteAsync(id, cancellationToken);

                if (!result)
                    return NotFound(new
                    {
                        success = false,
                        message = "Financial year not found.",
                        data = (object?)null,
                        errors = (string[]?)null
                    });

                return Ok(new
                {
                    success = true,
                    message = "Financial year deleted successfully.",
                    data = result,
                    errors = (string[]?)null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting financial year {Id}.", id);

                return StatusCode(500, new
                {
                    success = false,
                    message = "Failed to delete financial year.",
                    data = (object?)null,
                    errors = new[] { ex.Message }
                });
            }
        }
    }
}
