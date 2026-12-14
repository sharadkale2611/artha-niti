using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ArthaNiti.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class CitiesController : ControllerBase
    {
        private readonly ICityService _service;
        private readonly ILogger<CitiesController> _logger;

        public CitiesController(
            ICityService service,
            ILogger<CitiesController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // GET: api/Cities
        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.GetAllAsync(
                    cancellationToken);

                return Ok(new
                {
                    success = true,
                    message = "Cities retrieved successfully.",
                    data = result
                });
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Error retrieving cities.");

                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while retrieving cities."
                });
            }
        }

        // GET: api/Cities/1
        [HttpGet("{cityId:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> GetById(
            int cityId,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.GetByIdAsync(
                    cityId,
                    cancellationToken);

                if (result == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "City not found."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "City retrieved successfully.",
                    data = result
                });
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(
                    ex,
                    "Error retrieving CityId {CityId}.",
                    cityId);

                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while retrieving the city."
                });
            }
        }

        // GET: api/Cities/state/1
        [HttpGet("state/{stateId:int}")]
        public async Task<IActionResult> GetByStateId(
            int stateId,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.GetByStateIdAsync(
                    stateId,
                    cancellationToken);

                return Ok(new
                {
                    success = true,
                    message = "Cities retrieved successfully.",
                    data = result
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
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(
                    ex,
                    "Error retrieving cities for StateId {StateId}.",
                    stateId);

                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while retrieving state-wise cities."
                });
            }
        }

        // POST: api/Cities
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Create(
            [FromBody] CityCreateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                var cityId = await _service.CreateAsync(
                    dto,
                    cancellationToken);

                _logger.LogInformation(
                    "City {CityId} created successfully.",
                    cityId);

                return CreatedAtAction(
                    nameof(GetById),
                    new { cityId },
                    new
                    {
                        success = true,
                        message = "City created successfully.",
                        data = cityId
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
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Error creating city.");

                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while creating the city."
                });
            }
        }

        // PUT: api/Cities/1
        [HttpPut("{cityId:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Update(
            int cityId,
            [FromBody] CityUpdateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.UpdateAsync(
                    cityId,
                    dto,
                    cancellationToken);

                if (!result)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "City not found."
                    });
                }

                _logger.LogInformation(
                    "City {CityId} updated successfully.",
                    cityId);

                return Ok(new
                {
                    success = true,
                    message = "City updated successfully.",
                    data = result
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
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    success = false,
                    message = ex.Message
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
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(
                    ex,
                    "Error updating CityId {CityId}.",
                    cityId);

                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while updating the city."
                });
            }
        }

        // DELETE: api/Cities/1
        [HttpDelete("{cityId:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(
            int cityId,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.DeleteAsync(
                    cityId,
                    cancellationToken);

                if (!result)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "City not found."
                    });
                }

                _logger.LogInformation(
                    "City {CityId} deleted successfully.",
                    cityId);

                return Ok(new
                {
                    success = true,
                    message = "City deleted successfully.",
                    data = result
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    success = false,
                    message = ex.Message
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
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(
                    ex,
                    "Error deleting CityId {CityId}.",
                    cityId);

                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while deleting the city."
                });
            }
        }
    }
}
