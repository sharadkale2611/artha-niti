
using ArthaNiti.Application.DTOs.GSTReturns;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArthaNiti.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class GSTReturnsController : ControllerBase
    {
        private readonly IGSTReturnService _gstReturnService;
        private readonly ILogger<GSTReturnsController> _logger;

        public GSTReturnsController(
            IGSTReturnService gstReturnService,
            ILogger<GSTReturnsController> logger)
        {
            _gstReturnService = gstReturnService;
            _logger = logger;
        }

        // GET: api/GSTReturns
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
                    success = true,
                    message = "GST returns retrieved successfully.",
                    data = result
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving GST returns.");

                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while retrieving GST returns."
                });
            }
        }

        // GET: api/GSTReturns/{id}
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(
            long id,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _gstReturnService.GetByIdAsync(
                    id, cancellationToken);

                if (result == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "GST return not found."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "GST return retrieved successfully.",
                    data = result
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving GST return {Id}.", id);

                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while retrieving GST return."
                });
            }
        }

        // POST: api/GSTReturns
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] GSTReturnCreateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _gstReturnService.CreateAsync(
                    dto, cancellationToken);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.GSTReturnId },
                    new
                    {
                        success = true,
                        message = "GST return created successfully.",
                        data = result
                    });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating GST return.");

                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while creating GST return."
                });
            }
        }

        // PUT: api/GSTReturns/{id}
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] GSTReturnUpdateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _gstReturnService.UpdateAsync(
                    id, dto, cancellationToken);

                if (result == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "GST return not found."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "GST return updated successfully.",
                    data = result
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error updating GST return {Id}.", id);

                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while updating GST return."
                });
            }
        }

        // DELETE: api/GSTReturns/{id}
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(
            long id,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _gstReturnService.DeleteAsync(
                    id, cancellationToken);

                if (!result)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "GST return not found."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "GST return deleted successfully."
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error deleting GST return {Id}.", id);

                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while deleting GST return."
                });
            }
        }
    }
}
 