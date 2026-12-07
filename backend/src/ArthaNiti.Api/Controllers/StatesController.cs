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
    public class StatesController : ControllerBase
    {
        private readonly IStateService _service;
        private readonly ILogger<StatesController> _logger;

        public StatesController(
            IStateService service,
            ILogger<StatesController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // GET: api/States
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
                    message = "States retrieved successfully.",
                    data = result
                });
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Error retrieving states.");

                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while retrieving states."
                });
            }
        }

        // GET: api/States/1
        [HttpGet("{stateId:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> GetById(
            int stateId,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.GetByIdAsync(
                    stateId,
                    cancellationToken);

                if (result == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "State not found."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "State retrieved successfully.",
                    data = result
                });
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(
                    ex,
                    "Error retrieving StateId {StateId}.",
                    stateId);

                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while retrieving the state."
                });
            }
        }

        // GET: api/States/active
        [HttpGet("active")]
        public async Task<IActionResult> GetActive(
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.GetActiveAsync(
                    cancellationToken);

                return Ok(new
                {
                    success = true,
                    message = "Active states retrieved successfully.",
                    data = result
                });
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(
                    ex,
                    "Error retrieving active states.");

                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while retrieving active states."
                });
            }
        }

        // POST: api/States
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Create(
            [FromBody] StateCreateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                var stateId = await _service.CreateAsync(
                    dto,
                    cancellationToken);

                _logger.LogInformation(
                    "State {StateId} created successfully.",
                    stateId);

                return CreatedAtAction(
                    nameof(GetById),
                    new { stateId },
                    new
                    {
                        success = true,
                        message = "State created successfully.",
                        data = stateId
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
                _logger.LogError(ex, "Error creating state.");

                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while creating the state."
                });
            }
        }

        // PUT: api/States/1
        [HttpPut("{stateId:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Update(
            int stateId,
            [FromBody] StateUpdateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.UpdateAsync(
                    stateId,
                    dto,
                    cancellationToken);

                if (!result)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "State not found."
                    });
                }

                _logger.LogInformation(
                    "State {StateId} updated successfully.",
                    stateId);

                return Ok(new
                {
                    success = true,
                    message = "State updated successfully.",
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
                    "Error updating StateId {StateId}.",
                    stateId);

                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while updating the state."
                });
            }
        }

        // DELETE: api/States/1
        [HttpDelete("{stateId:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(
            int stateId,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.DeleteAsync(
                    stateId,
                    cancellationToken);

                if (!result)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "State not found."
                    });
                }

                _logger.LogInformation(
                    "State {StateId} deleted successfully.",
                    stateId);

                return Ok(new
                {
                    success = true,
                    message = "State deleted successfully.",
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
                    "Error deleting StateId {StateId}.",
                    stateId);

                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while deleting the state."
                });
            }
        }
    }
}
