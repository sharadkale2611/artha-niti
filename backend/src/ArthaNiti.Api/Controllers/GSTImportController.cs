
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ArthaNiti.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GSTImportController : ControllerBase
    {
        private readonly IGSTImportService _gstImportService;
        private readonly ILogger<GSTImportController> _logger;

        public GSTImportController(
            IGSTImportService gstImportService,
            ILogger<GSTImportController> logger)
        {
            _gstImportService = gstImportService;
            _logger = logger;
        }

        // GET: api/GSTImport
        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _gstImportService.GetAllAsync(
                    cancellationToken);

                return Ok(new
                {
                    Success = true,
                    Message = "GST Imports retrieved successfully.",
                    Data = result
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving GST Imports.");

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while retrieving GST Imports."
                });
            }
        }

        // GET: api/GSTImport/5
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
                        Message = "Invalid GST Import ID."
                    });

                var result = await _gstImportService.GetByIdAsync(
                    id, cancellationToken);

                if (result == null)
                    return NotFound(new
                    {
                        Success = false,
                        Message = "GST Import not found."
                    });

                return Ok(new
                {
                    Success = true,
                    Message = "GST Import retrieved successfully.",
                    Data = result
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving GST Import {Id}.", id);

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while retrieving GST Import."
                });
            }
        }

        // GET: api/GSTImport/client/1
        [HttpGet("client/{clientId:int}")]
        public async Task<IActionResult> GetByClient(
            int clientId,
            CancellationToken cancellationToken)
        {
            try
            {
                if (clientId <= 0)
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Invalid Client ID."
                    });

                var result = await _gstImportService.GetByClientAsync(
                    clientId, cancellationToken);

                return Ok(new
                {
                    Success = true,
                    Message = "Client GST Imports retrieved successfully.",
                    Data = result
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving GST Imports for Client {ClientId}.",
                    clientId);

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while retrieving Client GST Imports."
                });
            }
        }

        // POST: api/GSTImport
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] GSTImportCreateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Validation failed.",
                        Errors = ModelState
                    });

                var result = await _gstImportService.CreateAsync(
                    dto, cancellationToken);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.GSTImportId },
                    new
                    {
                        Success = true,
                        Message = "GST Import created successfully.",
                        Data = result
                    });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating GST Import.");

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while creating GST Import."
                });
            }
        }

        // PUT: api/GSTImport/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] GSTImportUpdateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Invalid GST Import ID."
                    });

                if (!ModelState.IsValid)
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Validation failed.",
                        Errors = ModelState
                    });

                var result = await _gstImportService.UpdateAsync(
                    id, dto, cancellationToken);

                if (result == null)
                    return NotFound(new
                    {
                        Success = false,
                        Message = "GST Import not found."
                    });

                return Ok(new
                {
                    Success = true,
                    Message = "GST Import updated successfully.",
                    Data = result
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error updating GST Import {Id}.", id);

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while updating GST Import."
                });
            }
        }

        
        // DELETE: api/GSTImport/5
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
                        Message = "Invalid GST Import ID."
                    });

                var result = await _gstImportService.DeleteAsync(
                    id, cancellationToken);

                if (!result)
                    return NotFound(new
                    {
                        Success = false,
                        Message = "GST Import not found."
                    });

                return Ok(new
                {
                    Success = true,
                    Message = "GST Import deleted successfully."
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error deleting GST Import {Id}.", id);

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while deleting GST Import."
                });
            }
        }
    }
}
