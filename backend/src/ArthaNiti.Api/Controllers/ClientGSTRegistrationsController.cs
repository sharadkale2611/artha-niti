using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ArthaNiti.Api.Controllers
{
    [Authorize(Roles = "Admin,STAFF")]
    [ApiController]
    [Route("api/[controller]")]
    public sealed class ClientGSTRegistrationsController : ControllerBase
    {
        private readonly IClientGSTRegistrationService _service;
        private readonly ILogger<ClientGSTRegistrationsController> _logger;

        public ClientGSTRegistrationsController(
            IClientGSTRegistrationService service,
            ILogger<ClientGSTRegistrationsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // POST: api/ClientGSTRegistrations
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] ClientGSTRegistrationCreateDto request)
        {
            try
            {
                var result = await _service.CreateAsync(
                    request,
                    GetTenantId(),
                    GetUserId());

                return Ok(Success(
                    result,
                    "GST registration created successfully."));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(Failure(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(Failure(ex.Message));
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(Failure(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Client GST registration creation failed.");

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    Failure("Unable to create GST registration."));
            }
        }

        // GET: api/ClientGSTRegistrations
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _service.GetAllAsync(GetTenantId());

                return Ok(Success(
                    result,
                    "GST registrations retrieved successfully."));
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(Failure(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Client GST registrations retrieval failed.");

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    Failure("Unable to retrieve GST registrations."));
            }
        }

        // GET: api/ClientGSTRegistrations/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(Failure("Invalid GST Registration ID."));
                }

                var result = await _service.GetByIdAsync(
                    id,
                    GetTenantId());

                if (result == null)
                {
                    return NotFound(Failure("GST registration not found."));
                }

                return Ok(Success(
                    result,
                    "GST registration retrieved successfully."));
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(Failure(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "GST registration retrieval failed for ID {Id}.",
                    id);

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    Failure("Unable to retrieve GST registration."));
            }
        }

        // PUT: api/ClientGSTRegistrations/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] ClientGSTRegistrationUpdateDto request)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(Failure("Invalid GST Registration ID."));
                }

                var result = await _service.UpdateAsync(
                    id,
                    request,
                    GetTenantId(),
                    GetUserId());

                if (result == null)
                {
                    return NotFound(Failure("GST registration not found."));
                }

                return Ok(Success(
                    result,
                    "GST registration updated successfully."));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(Failure(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(Failure(ex.Message));
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(Failure(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "GST registration update failed for ID {Id}.",
                    id);

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    Failure("Unable to update GST registration."));
            }
        }

        // DELETE: api/ClientGSTRegistrations/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(Failure("Invalid GST Registration ID."));
                }

                var result = await _service.DeleteAsync(
                    id,
                    GetTenantId(),
                    GetUserId());

                if (!result)
                {
                    return NotFound(Failure("GST registration not found."));
                }

                return Ok(Success(
                    result,
                    "GST registration deleted successfully."));
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(Failure(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "GST registration deletion failed for ID {Id}.",
                    id);

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    Failure("Unable to delete GST registration."));
            }
        }

        // GET: api/ClientGSTRegistrations/client/3
        [HttpGet("client/{clientId:int}")]
        public async Task<IActionResult> GetByClientId(int clientId)
        {
            try
            {
                if (clientId <= 0)
                {
                    return BadRequest(Failure("Invalid Client ID."));
                }

                var result = await _service.GetByClientIdAsync(
                    clientId,
                    GetTenantId());

                return Ok(Success(
                    result,
                    "GST registrations retrieved successfully."));
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(Failure(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "GST registrations retrieval failed for Client ID {ClientId}.",
                    clientId);

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    Failure("Unable to retrieve GST registrations."));
            }
        }

        // GET: api/ClientGSTRegistrations/summary
        // GET: api/ClientGSTRegistrations/summary?clientId=3
        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary(
            [FromQuery] int? clientId = null)
        {
            try
            {
                if (clientId.HasValue && clientId.Value <= 0)
                {
                    return BadRequest(Failure("Invalid Client ID."));
                }

                var result = await _service.GetSummaryAsync(
                    GetTenantId(),
                    clientId);

                return Ok(Success(
                    result,
                    "GST registration summary retrieved successfully."));
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(Failure(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "GST registration summary retrieval failed.");

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    Failure("Unable to retrieve GST registration summary."));
            }
        }

        private string GetUserId()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new UnauthorizedAccessException(
                    "Invalid user context.");
            }

            return userId;
        }

        private int GetTenantId()
        {
            var tenantClaim = User.FindFirst("TenantId")?.Value
                ?? User.FindFirst("tenantId")?.Value;

            if (!int.TryParse(tenantClaim, out var tenantId)
                || tenantId <= 0)
            {
                throw new UnauthorizedAccessException(
                    "A valid tenant context is required.");
            }

            return tenantId;
        }

        private static ApiResponse<T> Success<T>(
            T data,
            string message) => new()
            {
                Success = true,
                Message = message,
                Data = data
            };

        private static ApiResponse<object> Failure(string message) => new()
        {
            Success = false,
            Message = message
        };
    }
}