
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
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
    public class DocumentFolderController : ControllerBase
    {
        private readonly IDocumentFolderService _service;
        private readonly ILogger<DocumentFolderController> _logger;

        public DocumentFolderController(
            IDocumentFolderService service,
            ILogger<DocumentFolderController> logger)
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

                return Ok(new ApiResponse<IEnumerable<DocumentFolderResponseDto>>
                {
                    Success = true,
                    Message = "Document folders retrieved successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<IEnumerable<DocumentFolderResponseDto>>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = null,
                    Errors = new List<string> { ex.Message }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving DocumentFolder records.");

                return StatusCode(500,
                    new ApiResponse<IEnumerable<DocumentFolderResponseDto>>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while retrieving document folders.",
                        Data = null,
                        Errors = new List<string>
                        {
                            ex.InnerException?.Message ?? ex.Message
                        }
                    });
            }
        }

        // GET BY ID
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(
            long id,
            CancellationToken cancellationToken)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new ApiResponse<DocumentFolderResponseDto>
                    {
                        Success = false,
                        Message = "Invalid Document Folder ID.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "Document Folder ID must be greater than zero."
                        }
                    });
                }

                var result = await _service.GetByIdAsync(
                    id, cancellationToken);

                if (result == null)
                {
                    return NotFound(new ApiResponse<DocumentFolderResponseDto>
                    {
                        Success = false,
                        Message = "Document folder not found.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "No document folder exists with the specified ID."
                        }
                    });
                }

                return Ok(new ApiResponse<DocumentFolderResponseDto>
                {
                    Success = true,
                    Message = "Document folder retrieved successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<DocumentFolderResponseDto>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = null,
                    Errors = new List<string> { ex.Message }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving DocumentFolder with ID {Id}.", id);

                return StatusCode(500,
                    new ApiResponse<DocumentFolderResponseDto>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while retrieving document folder.",
                        Data = null,
                        Errors = new List<string>
                        {
                            ex.InnerException?.Message ?? ex.Message
                        }
                    });
            }
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] DocumentFolderCreateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest(new ApiResponse<DocumentFolderResponseDto>
                    {
                        Success = false,
                        Message = "Invalid request.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "Request body cannot be null."
                        }
                    });
                }

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage)
                            ? "A validation error occurred."
                            : e.ErrorMessage)
                        .ToList();

                    return BadRequest(new ApiResponse<DocumentFolderResponseDto>
                    {
                        Success = false,
                        Message = "Validation failed.",
                        Data = null,
                        Errors = errors
                    });
                }

                var result = await _service.CreateAsync(
                    dto, cancellationToken);

                return StatusCode(201,
                    new ApiResponse<DocumentFolderResponseDto>
                    {
                        Success = true,
                        Message = "Document folder created successfully.",
                        Data = result,
                        Errors = new List<string>()
                    });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "Document folder creation validation failed.");

                return Conflict(new ApiResponse<DocumentFolderResponseDto>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = null,
                    Errors = new List<string> { ex.Message }
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<DocumentFolderResponseDto>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = null,
                    Errors = new List<string> { ex.Message }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error creating DocumentFolder.");

                return StatusCode(500,
                    new ApiResponse<DocumentFolderResponseDto>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while creating document folder.",
                        Data = null,
                        Errors = new List<string>
                        {
                            ex.InnerException?.Message ?? ex.Message
                        }
                    });
            }
        }

        // UPDATE
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] DocumentFolderUpdateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new ApiResponse<DocumentFolderResponseDto>
                    {
                        Success = false,
                        Message = "Invalid Document Folder ID.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "Document Folder ID must be greater than zero."
                        }
                    });
                }

                if (dto == null)
                {
                    return BadRequest(new ApiResponse<DocumentFolderResponseDto>
                    {
                        Success = false,
                        Message = "Invalid request.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "Request body cannot be null."
                        }
                    });
                }

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage)
                            ? "A validation error occurred."
                            : e.ErrorMessage)
                        .ToList();

                    return BadRequest(new ApiResponse<DocumentFolderResponseDto>
                    {
                        Success = false,
                        Message = "Validation failed.",
                        Data = null,
                        Errors = errors
                    });
                }

                var result = await _service.UpdateAsync(
                    id, dto, cancellationToken);

                if (result == null)
                {
                    return NotFound(new ApiResponse<DocumentFolderResponseDto>
                    {
                        Success = false,
                        Message = "Document folder not found.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "No document folder exists with the specified ID."
                        }
                    });
                }

                return Ok(new ApiResponse<DocumentFolderResponseDto>
                {
                    Success = true,
                    Message = "Document folder updated successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "Document folder update validation failed.");

                return Conflict(new ApiResponse<DocumentFolderResponseDto>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = null,
                    Errors = new List<string> { ex.Message }
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<DocumentFolderResponseDto>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = null,
                    Errors = new List<string> { ex.Message }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error updating DocumentFolder with ID {Id}.", id);

                return StatusCode(500,
                    new ApiResponse<DocumentFolderResponseDto>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while updating document folder.",
                        Data = null,
                        Errors = new List<string>
                        {
                            ex.InnerException?.Message ?? ex.Message
                        }
                    });
            }
        }

        // UPDATE STATUS
        [HttpPatch("{id:long}/status")]
        public async Task<IActionResult> UpdateStatus(
            long id,
            [FromQuery] bool isActive,
            CancellationToken cancellationToken)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Invalid Document Folder ID.",
                        Data = false,
                        Errors = new List<string>
                        {
                            "Document Folder ID must be greater than zero."
                        }
                    });
                }

                var updated = await _service.UpdateStatusAsync(
                    id, isActive, cancellationToken);

                if (!updated)
                {
                    return NotFound(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Document folder not found.",
                        Data = false,
                        Errors = new List<string>
                        {
                            "No document folder exists with the specified ID."
                        }
                    });
                }

                return Ok(new ApiResponse<bool>
                {
                    Success = true,
                    Message = "Document folder status updated successfully.",
                    Data = true,
                    Errors = new List<string>()
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<bool>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = false,
                    Errors = new List<string> { ex.Message }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error updating DocumentFolder status. ID: {Id}", id);

                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = "An unexpected error occurred while updating document folder status.",
                    Data = false,
                    Errors = new List<string>
                    {
                        ex.InnerException?.Message ?? ex.Message
                    }
                });
            }
        }

        // DELETE - SOFT DELETE
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(
            long id,
            CancellationToken cancellationToken)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Invalid Document Folder ID.",
                        Data = false,
                        Errors = new List<string>
                        {
                            "Document Folder ID must be greater than zero."
                        }
                    });
                }

                var deleted = await _service.DeleteAsync(
                    id, cancellationToken);

                if (!deleted)
                {
                    return NotFound(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Document folder not found.",
                        Data = false,
                        Errors = new List<string>
                        {
                            "No document folder exists with the specified ID."
                        }
                    });
                }

                return Ok(new ApiResponse<bool>
                {
                    Success = true,
                    Message = "Document folder deleted successfully.",
                    Data = true,
                    Errors = new List<string>()
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<bool>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = false,
                    Errors = new List<string> { ex.Message }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error deleting DocumentFolder with ID {Id}.", id);

                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = "An unexpected error occurred while deleting document folder.",
                    Data = false,
                    Errors = new List<string>
                    {
                        ex.InnerException?.Message ?? ex.Message
                    }
                });
            }
        }

        // GET BY CLIENT ID
        [HttpGet("client/{clientId:long}")]
        public async Task<IActionResult> GetByClient(
            long clientId,
            CancellationToken cancellationToken)
        {
            try
            {
                if (clientId <= 0)
                {
                    return BadRequest(
                        new ApiResponse<IEnumerable<DocumentFolderResponseDto>>
                        {
                            Success = false,
                            Message = "Invalid Client ID.",
                            Data = null,
                            Errors = new List<string>
                            {
                                "Client ID must be greater than zero."
                            }
                        });
                }

                var result = await _service.GetByClientAsync(
                    clientId, cancellationToken);

                return Ok(
                    new ApiResponse<IEnumerable<DocumentFolderResponseDto>>
                    {
                        Success = true,
                        Message = "Client document folders retrieved successfully.",
                        Data = result,
                        Errors = new List<string>()
                    });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(
                    new ApiResponse<IEnumerable<DocumentFolderResponseDto>>
                    {
                        Success = false,
                        Message = ex.Message,
                        Data = null,
                        Errors = new List<string> { ex.Message }
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving document folders for Client ID {ClientId}.",
                    clientId);

                return StatusCode(500,
                    new ApiResponse<IEnumerable<DocumentFolderResponseDto>>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while retrieving client document folders.",
                        Data = null,
                        Errors = new List<string>
                        {
                            ex.InnerException?.Message ?? ex.Message
                        }
                    });
            }
        }
    }
}
