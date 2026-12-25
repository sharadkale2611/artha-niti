using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.DTOs.GSTAttachments;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ArthaNiti.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GSTAttachmentsController : ControllerBase
    {
        private readonly IGSTAttachmentService _service;
        private readonly ILogger<GSTAttachmentsController> _logger;

        public GSTAttachmentsController(
            IGSTAttachmentService service,
            ILogger<GSTAttachmentsController> logger)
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

                return Ok(new ApiResponse<IEnumerable<GSTAttachmentResponseDto>>
                {
                    Success = true,
                    Message = "GST attachments retrieved successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(
                    new ApiResponse<IEnumerable<GSTAttachmentResponseDto>>
                    {
                        Success = false,
                        Message = "Unauthorized.",
                        Data = null,
                        Errors = new List<string> { "Unauthorized." }
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving GST attachments.");

                return StatusCode(500,
                    new ApiResponse<IEnumerable<GSTAttachmentResponseDto>>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while retrieving GST attachments.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "An unexpected error occurred."
                        }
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
                    return BadRequest(new ApiResponse<GSTAttachmentResponseDto>
                    {
                        Success = false,
                        Message = "Invalid GST Attachment ID.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "GST Attachment ID must be greater than zero."
                        }
                    });

                var result = await _service.GetByIdAsync(
                    id, cancellationToken);

                if (result == null)
                    return NotFound(new ApiResponse<GSTAttachmentResponseDto>
                    {
                        Success = false,
                        Message = "GST attachment not found.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "No GST attachment exists with the specified ID."
                        }
                    });

                return Ok(new ApiResponse<GSTAttachmentResponseDto>
                {
                    Success = true,
                    Message = "GST attachment retrieved successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new ApiResponse<GSTAttachmentResponseDto>
                {
                    Success = false,
                    Message = "Unauthorized.",
                    Data = null,
                    Errors = new List<string> { "Unauthorized." }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error retrieving GST attachment with ID {Id}.",
                    id);

                return StatusCode(500,
                    new ApiResponse<GSTAttachmentResponseDto>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while retrieving GST attachment.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "An unexpected error occurred."
                        }
                    });
            }
        }

        // CREATE / FILE UPLOAD
        [HttpPost]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(11 * 1024 * 1024)]
        public async Task<IActionResult> Create(
            [FromForm] GSTAttachmentCreateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                if (dto == null)
                    return BadRequest(new ApiResponse<GSTAttachmentResponseDto>
                    {
                        Success = false,
                        Message = "Invalid upload request.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "Please provide attachment details and a file."
                        }
                    });

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage)
                            ? "A validation error occurred."
                            : e.ErrorMessage)
                        .ToList();

                    return BadRequest(new ApiResponse<GSTAttachmentResponseDto>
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
                    new ApiResponse<GSTAttachmentResponseDto>
                    {
                        Success = true,
                        Message = "GST attachment uploaded successfully.",
                        Data = result,
                        Errors = new List<string>()
                    });
            }
            catch (InvalidOperationException ex)
            {
                var message = GetSafeValidationMessage(ex.Message);

                _logger.LogWarning(
                    ex,
                    "GST attachment upload validation failed.");

                return BadRequest(new ApiResponse<GSTAttachmentResponseDto>
                {
                    Success = false,
                    Message = message,
                    Data = null,
                    Errors = new List<string> { message }
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new ApiResponse<GSTAttachmentResponseDto>
                {
                    Success = false,
                    Message = "Unauthorized.",
                    Data = null,
                    Errors = new List<string> { "Unauthorized." }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading GST attachment.");

                return StatusCode(500,
                    new ApiResponse<GSTAttachmentResponseDto>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while uploading GST attachment.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "An unexpected error occurred."
                        }
                    });
            }
        }

        // UPDATE / REPLACE FILE
        [HttpPut("{id:int}")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(11 * 1024 * 1024)]
        public async Task<IActionResult> Update(
            int id,
            [FromForm] GSTAttachmentUpdateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new ApiResponse<GSTAttachmentResponseDto>
                    {
                        Success = false,
                        Message = "Invalid GST Attachment ID.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "GST Attachment ID must be greater than zero."
                        }
                    });

                if (dto == null)
                    return BadRequest(new ApiResponse<GSTAttachmentResponseDto>
                    {
                        Success = false,
                        Message = "Invalid request.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "Request body cannot be null."
                        }
                    });

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage)
                            ? "A validation error occurred."
                            : e.ErrorMessage)
                        .ToList();

                    return BadRequest(new ApiResponse<GSTAttachmentResponseDto>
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
                    return NotFound(new ApiResponse<GSTAttachmentResponseDto>
                    {
                        Success = false,
                        Message = "GST attachment not found.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "No GST attachment exists with the specified ID."
                        }
                    });

                return Ok(new ApiResponse<GSTAttachmentResponseDto>
                {
                    Success = true,
                    Message = "GST attachment updated successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (InvalidOperationException ex)
            {
                var message = GetSafeValidationMessage(ex.Message);

                return BadRequest(new ApiResponse<GSTAttachmentResponseDto>
                {
                    Success = false,
                    Message = message,
                    Data = null,
                    Errors = new List<string> { message }
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new ApiResponse<GSTAttachmentResponseDto>
                {
                    Success = false,
                    Message = "Unauthorized.",
                    Data = null,
                    Errors = new List<string> { "Unauthorized." }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error updating GST attachment with ID {Id}.",
                    id);

                return StatusCode(500,
                    new ApiResponse<GSTAttachmentResponseDto>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while updating GST attachment.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "An unexpected error occurred."
                        }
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
                if (id <= 0)
                    return BadRequest(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Invalid GST Attachment ID.",
                        Data = false,
                        Errors = new List<string>
                        {
                            "GST Attachment ID must be greater than zero."
                        }
                    });

                var deleted = await _service.DeleteAsync(
                    id, cancellationToken);

                if (!deleted)
                    return NotFound(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "GST attachment not found.",
                        Data = false,
                        Errors = new List<string>
                        {
                            "No GST attachment exists with the specified ID."
                        }
                    });

                return Ok(new ApiResponse<bool>
                {
                    Success = true,
                    Message = "GST attachment deleted successfully.",
                    Data = true,
                    Errors = new List<string>()
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Unauthorized.",
                    Data = false,
                    Errors = new List<string> { "Unauthorized." }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error deleting GST attachment with ID {Id}.",
                    id);

                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = "An unexpected error occurred while deleting GST attachment.",
                    Data = false,
                    Errors = new List<string>
                    {
                        "An unexpected error occurred."
                    }
                });
            }
        }

        // GET BY CLIENT
        [HttpGet("client/{clientId:int}")]
        public async Task<IActionResult> GetByClient(
            int clientId,
            CancellationToken cancellationToken)
        {
            try
            {
                if (clientId <= 0)
                    return BadRequest(
                        new ApiResponse<IEnumerable<GSTAttachmentResponseDto>>
                        {
                            Success = false,
                            Message = "Invalid Client ID.",
                            Data = null,
                            Errors = new List<string>
                            {
                                "Client ID must be greater than zero."
                            }
                        });

                var result = await _service.GetByClientAsync(
                    clientId, cancellationToken);

                return Ok(
                    new ApiResponse<IEnumerable<GSTAttachmentResponseDto>>
                    {
                        Success = true,
                        Message = "Client GST attachments retrieved successfully.",
                        Data = result,
                        Errors = new List<string>()
                    });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(
                    new ApiResponse<IEnumerable<GSTAttachmentResponseDto>>
                    {
                        Success = false,
                        Message = "Unauthorized.",
                        Data = null,
                        Errors = new List<string> { "Unauthorized." }
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error retrieving GST attachments for Client ID {ClientId}.",
                    clientId);

                return StatusCode(500,
                    new ApiResponse<IEnumerable<GSTAttachmentResponseDto>>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while retrieving client GST attachments.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "An unexpected error occurred."
                        }
                    });
            }
        }

        // PREVIEW
        [HttpGet("{id:int}/preview")]
        public async Task<IActionResult> Preview(
            int id,
            CancellationToken cancellationToken)
        {
            return await StreamAttachment(
                id, false, cancellationToken);
        }

        // DOWNLOAD
        [HttpGet("{id:int}/download")]
        public async Task<IActionResult> Download(
            int id,
            CancellationToken cancellationToken)
        {
            return await StreamAttachment(
                id, true, cancellationToken);
        }

        // STREAM FILE
        private async Task<IActionResult> StreamAttachment(
            int id,
            bool download,
            CancellationToken cancellationToken)
        {
            if (id <= 0)
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid GST Attachment ID.",
                    Data = null,
                    Errors = new List<string>
                    {
                        "GST Attachment ID must be greater than zero."
                    }
                });

            try
            {
                var file = await _service.GetFileAsync(
                    id, cancellationToken);

                if (file == null)
                    return NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "GST attachment or file not found.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "GST attachment or file not found."
                        }
                    });

                var contentType = GetContentType(file.Value.FileName);

                return download
                    ? File(
                        file.Value.Content,
                        contentType,
                        file.Value.FileName,
                        true)
                    : File(
                        file.Value.Content,
                        contentType,
                        true);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Unauthorized.",
                    Data = null,
                    Errors = new List<string> { "Unauthorized." }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error streaming GST attachment with ID {Id}.",
                    id);

                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "An unexpected error occurred while retrieving GST attachment.",
                    Data = null,
                    Errors = new List<string>
                    {
                        "An unexpected error occurred."
                    }
                });
            }
        }

        // CONTENT TYPE
        private static string GetContentType(string fileName)
        {
            return Path.GetExtension(fileName).ToLowerInvariant() switch
            {
                ".pdf" => "application/pdf",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };
        }

        // SAFE VALIDATION MESSAGES
        private static string GetSafeValidationMessage(string message)
        {
            var safeMessages = new[]
            {
                "Valid ClientId is required.",
                "Valid ReferenceId is required.",
                "Valid ReferenceType is required.",
                "Please select an attachment.",
                "Empty files are not allowed.",
                "Maximum file size allowed is 10 MB.",
                "Only PDF, JPG, JPEG and PNG files are allowed.",
                "Invalid file content. The uploaded file is not valid.",
                "Invalid attachment storage path.",
                "Upload a replacement attachment when changing the client."
            };

            return safeMessages.Contains(message, StringComparer.Ordinal)
                ? message
                : "The request could not be completed.";
        }
    }
}