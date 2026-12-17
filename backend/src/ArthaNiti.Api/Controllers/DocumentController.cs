
using ArthaNiti.Application.DTOs;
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
    public class DocumentController : ControllerBase
    {
        private readonly IDocumentService _service;
        private readonly ILogger<DocumentController> _logger;

        public DocumentController(
            IDocumentService service,
            ILogger<DocumentController> logger)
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

                return Ok(new ApiResponse<IEnumerable<DocumentResponseDto>>
                {
                    Success = true,
                    Message = "Documents retrieved successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new ApiResponse<IEnumerable<DocumentResponseDto>>
                {
                    Success = false,
                    Message = "Unauthorized.",
                    Data = null,
                    Errors = new List<string> { "Unauthorized." }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving Documents.");

                return StatusCode(500,
                    new ApiResponse<IEnumerable<DocumentResponseDto>>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while retrieving documents.",
                        Data = null,
                        Errors = new List<string> { "An unexpected error occurred." }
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
                    return BadRequest(new ApiResponse<DocumentResponseDto>
                    {
                        Success = false,
                        Message = "Invalid Document ID.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "Document ID must be greater than zero."
                        }
                    });

                var result = await _service.GetByIdAsync(
                    id, cancellationToken);

                if (result == null)
                    return NotFound(new ApiResponse<DocumentResponseDto>
                    {
                        Success = false,
                        Message = "Document not found.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "No document exists with the specified ID."
                        }
                    });

                return Ok(new ApiResponse<DocumentResponseDto>
                {
                    Success = true,
                    Message = "Document retrieved successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new ApiResponse<DocumentResponseDto>
                {
                    Success = false,
                    Message = "Unauthorized.",
                    Data = null,
                    Errors = new List<string> { "Unauthorized." }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving Document with ID {Id}.", id);

                return StatusCode(500,
                    new ApiResponse<DocumentResponseDto>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while retrieving document.",
                        Data = null,
                        Errors = new List<string> { "An unexpected error occurred." }
                    });
            }
        }

        // CREATE / PDF UPLOAD
        [HttpPost]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(11 * 1024 * 1024)]
        public async Task<IActionResult> Create(
            [FromForm] DocumentCreateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest(new ApiResponse<DocumentResponseDto>
                    {
                        Success = false,
                        Message = "Invalid upload request.",
                        Data = null,
                        Errors = new List<string>
                        {
                            "Please provide document details and a PDF file."
                        }
                    });
                }

                if (!ModelState.IsValid)
                {
                    var errors = ModelState
                        .SelectMany(x => x.Value!.Errors)
                        .Select(x => string.IsNullOrWhiteSpace(x.ErrorMessage)
                            ? "A validation error occurred."
                            : x.ErrorMessage)
                        .ToList();

                    return BadRequest(new ApiResponse<DocumentResponseDto>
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
                    new ApiResponse<DocumentResponseDto>
                    {
                        Success = true,
                        Message = "Document uploaded successfully.",
                        Data = result,
                        Errors = new List<string>()
                    });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "Document upload validation failed.");

                var message = GetSafeValidationMessage(ex.Message);
                return BadRequest(new ApiResponse<DocumentResponseDto>
                {
                    Success = false,
                    Message = message,
                    Data = null,
                    Errors = new List<string> { message }
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new ApiResponse<DocumentResponseDto>
                {
                    Success = false,
                    Message = "Unauthorized.",
                    Data = null,
                    Errors = new List<string> { "Unauthorized." }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading Document.");

                return StatusCode(500,
                    new ApiResponse<DocumentResponseDto>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while uploading document.",
                        Data = null,
                        Errors = new List<string> { "An unexpected error occurred." }
                    });
            }
        }

        // UPDATE METADATA
        //[HttpPut("{id:long}")]
        //public async Task<IActionResult> Update(
        //    long id,
        //    [FromBody] DocumentUpdateDto dto,
        //    CancellationToken cancellationToken)
        //{
        //    try
        //    {
        //        if (id <= 0)
        //            return BadRequest(new ApiResponse<DocumentResponseDto>
        //            {
        //                Success = false,
        //                Message = "Invalid Document ID.",
        //                Data = null,
        //                Errors = new List<string>
        //                {
        //                    "Document ID must be greater than zero."
        //                }
        //            });

        //        if (dto == null)
        //            return BadRequest(new ApiResponse<DocumentResponseDto>
        //            {
        //                Success = false,
        //                Message = "Invalid request.",
        //                Data = null,
        //                Errors = new List<string>
        //                {
        //                    "Request body cannot be null."
        //                }
        //            });

        //        if (!ModelState.IsValid)
        //        {
        //            var errors = ModelState.Values
        //                .SelectMany(v => v.Errors)
        //                .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage)
        //                    ? "A validation error occurred."
        //                    : e.ErrorMessage)
        //                .ToList();

        //            return BadRequest(new ApiResponse<DocumentResponseDto>
        //            {
        //                Success = false,
        //                Message = "Validation failed.",
        //                Data = null,
        //                Errors = errors
        //            });
        //        }

        //        var result = await _service.UpdateAsync(
        //            id, dto, cancellationToken);

        //        if (result == null)
        //            return NotFound(new ApiResponse<DocumentResponseDto>
        //            {
        //                Success = false,
        //                Message = "Document not found.",
        //                Data = null,
        //                Errors = new List<string>
        //                {
        //                    "No document exists with the specified ID."
        //                }
        //            });

        //        return Ok(new ApiResponse<DocumentResponseDto>
        //        {
        //            Success = true,
        //            Message = "Document updated successfully.",
        //            Data = result,
        //            Errors = new List<string>()
        //        });
        //    }
        //    catch (InvalidOperationException ex)
        //    {
        //        return BadRequest(new ApiResponse<DocumentResponseDto>
        //        {
        //            Success = false,
        //            Message = ex.Message,
        //            Data = null,
        //            Errors = new List<string> { ex.Message }
        //        });
        //    }
        //    catch (UnauthorizedAccessException ex)
        //    {
        //        return Unauthorized(new ApiResponse<DocumentResponseDto>
        //        {
        //            Success = false,
        //            Message = ex.Message,
        //            Data = null,
        //            Errors = new List<string> { ex.Message }
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex,
        //            "Error updating Document with ID {Id}.", id);

        //        return StatusCode(500,
        //            new ApiResponse<DocumentResponseDto>
        //            {
        //                Success = false,
        //                Message = "An unexpected error occurred while updating document.",
        //                Data = null,
        //                Errors = new List<string>
        //                {
        //                    ex.InnerException?.Message ?? ex.Message
        //                }
        //            });
        //    }
        //}
        [HttpPut("{id:long}")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(11 * 1024 * 1024)]
        public async Task<IActionResult> Update(
    long id,
    [FromForm] DocumentUpdateDto dto,
    CancellationToken cancellationToken)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new ApiResponse<DocumentResponseDto>
                    {
                        Success = false,
                        Message = "Invalid Document ID.",
                        Data = null,
                        Errors = new List<string>
                {
                    "Document ID must be greater than zero."
                }
                    });
                }

                if (dto == null)
                {
                    return BadRequest(new ApiResponse<DocumentResponseDto>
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

                    return BadRequest(new ApiResponse<DocumentResponseDto>
                    {
                        Success = false,
                        Message = "Validation failed.",
                        Data = null,
                        Errors = errors
                    });
                }

                var result = await _service.UpdateAsync(
                    id,
                    dto,
                    cancellationToken);

                if (result == null)
                {
                    return NotFound(new ApiResponse<DocumentResponseDto>
                    {
                        Success = false,
                        Message = "Document not found.",
                        Data = null,
                        Errors = new List<string>
                {
                    "No document exists with the specified ID."
                }
                    });
                }

                return Ok(new ApiResponse<DocumentResponseDto>
                {
                    Success = true,
                    Message = "Document updated successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (InvalidOperationException ex)
            {
                var message = GetSafeValidationMessage(ex.Message);
                return BadRequest(new ApiResponse<DocumentResponseDto>
                {
                    Success = false,
                    Message = message,
                    Data = null,
                    Errors = new List<string> { message }
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new ApiResponse<DocumentResponseDto>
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
                    "Error updating Document with ID {Id}.",
                    id);

                return StatusCode(500,
                    new ApiResponse<DocumentResponseDto>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while updating document.",
                        Data = null,
                        Errors = new List<string> { "An unexpected error occurred." }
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
                    return BadRequest(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Invalid Document ID.",
                        Data = false,
                        Errors = new List<string>
                        {
                            "Document ID must be greater than zero."
                        }
                    });

                var updated = await _service.UpdateStatusAsync(
                    id, isActive, cancellationToken);

                if (!updated)
                    return NotFound(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Document not found.",
                        Data = false,
                        Errors = new List<string>
                        {
                            "No document exists with the specified ID."
                        }
                    });

                return Ok(new ApiResponse<bool>
                {
                    Success = true,
                    Message = "Document status updated successfully.",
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
                _logger.LogError(ex,
                    "Error updating Document status. ID: {Id}", id);

                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = "An unexpected error occurred while updating document status.",
                    Data = false,
                    Errors = new List<string> { "An unexpected error occurred." }
                });
            }
        }

        // SOFT DELETE
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(
            long id,
            CancellationToken cancellationToken)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Invalid Document ID.",
                        Data = false,
                        Errors = new List<string>
                        {
                            "Document ID must be greater than zero."
                        }
                    });

                var deleted = await _service.DeleteAsync(
                    id, cancellationToken);

                if (!deleted)
                    return NotFound(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Document not found.",
                        Data = false,
                        Errors = new List<string>
                        {
                            "No document exists with the specified ID."
                        }
                    });

                return Ok(new ApiResponse<bool>
                {
                    Success = true,
                    Message = "Document deleted successfully.",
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
                _logger.LogError(ex,
                    "Error deleting Document with ID {Id}.", id);

                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = "An unexpected error occurred while deleting document.",
                    Data = false,
                    Errors = new List<string> { "An unexpected error occurred." }
                });
            }
        }

        // GET BY CLIENT
        [HttpGet("client/{clientId:long}")]
        public async Task<IActionResult> GetByClient(
            long clientId,
            CancellationToken cancellationToken)
        {
            try
            {
                if (clientId <= 0)
                    return BadRequest(
                        new ApiResponse<IEnumerable<DocumentResponseDto>>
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
                    new ApiResponse<IEnumerable<DocumentResponseDto>>
                    {
                        Success = true,
                        Message = "Client documents retrieved successfully.",
                        Data = result,
                        Errors = new List<string>()
                    });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(
                    new ApiResponse<IEnumerable<DocumentResponseDto>>
                    {
                        Success = false,
                        Message = "Unauthorized.",
                        Data = null,
                        Errors = new List<string> { "Unauthorized." }
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving documents for Client ID {ClientId}.",
                    clientId);

                return StatusCode(500,
                    new ApiResponse<IEnumerable<DocumentResponseDto>>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while retrieving client documents.",
                        Data = null,
                        Errors = new List<string> { "An unexpected error occurred." }
                    });
            }
        }

        [HttpGet("trash")]
        public async Task<IActionResult> GetTrash(
            CancellationToken cancellationToken)
        {
            try
            {
                if (!await _service.CanManageTrashAsync(cancellationToken))
                    return StatusCode(403,
                        new ApiResponse<IEnumerable<DocumentResponseDto>>
                        {
                            Success = false,
                            Message = "Forbidden.",
                            Data = null,
                            Errors = new List<string> { "Forbidden." }
                        });

                var result = await _service.GetTrashAsync(cancellationToken);
                return Ok(new ApiResponse<IEnumerable<DocumentResponseDto>>
                {
                    Success = true,
                    Message = "Deleted documents retrieved successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(
                    new ApiResponse<IEnumerable<DocumentResponseDto>>
                    {
                        Success = false,
                        Message = "Unauthorized.",
                        Data = null,
                        Errors = new List<string> { "Unauthorized." }
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving deleted documents.");
                return StatusCode(500,
                    new ApiResponse<IEnumerable<DocumentResponseDto>>
                    {
                        Success = false,
                        Message = "An unexpected error occurred while retrieving deleted documents.",
                        Data = null,
                        Errors = new List<string> { "An unexpected error occurred." }
                    });
            }
        }

        [HttpPatch("{id:long}/restore")]
        public async Task<IActionResult> Restore(
            long id,
            CancellationToken cancellationToken)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new ApiResponse<DocumentResponseDto>
                    {
                        Success = false,
                        Message = "Invalid Document ID.",
                        Data = null,
                        Errors = new List<string> { "Document ID must be greater than zero." }
                    });

                if (!await _service.CanManageTrashAsync(cancellationToken))
                    return StatusCode(403,
                        new ApiResponse<DocumentResponseDto>
                        {
                            Success = false,
                            Message = "Forbidden.",
                            Data = null,
                            Errors = new List<string> { "Forbidden." }
                        });

                var result = await _service.RestoreAsync(id, cancellationToken);
                if (result == null)
                    return NotFound(new ApiResponse<DocumentResponseDto>
                    {
                        Success = false,
                        Message = "Deleted document not found.",
                        Data = null,
                        Errors = new List<string> { "Deleted document not found." }
                    });

                return Ok(new ApiResponse<DocumentResponseDto>
                {
                    Success = true,
                    Message = "Document restored successfully.",
                    Data = result,
                    Errors = new List<string>()
                });
            }
            catch (InvalidOperationException ex)
            {
                var message = GetSafeValidationMessage(ex.Message);
                return BadRequest(new ApiResponse<DocumentResponseDto>
                {
                    Success = false,
                    Message = message,
                    Data = null,
                    Errors = new List<string> { message }
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new ApiResponse<DocumentResponseDto>
                {
                    Success = false,
                    Message = "Unauthorized.",
                    Data = null,
                    Errors = new List<string> { "Unauthorized." }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error restoring Document with ID {Id}.", id);
                return StatusCode(500, new ApiResponse<DocumentResponseDto>
                {
                    Success = false,
                    Message = "An unexpected error occurred while restoring document.",
                    Data = null,
                    Errors = new List<string> { "An unexpected error occurred." }
                });
            }
        }

        [HttpGet("{id:long}/preview")]
        public async Task<IActionResult> Preview(
            long id,
            CancellationToken cancellationToken)
        {
            return await StreamDocument(id, download: false, cancellationToken);
        }

        [HttpGet("{id:long}/download")]
        public async Task<IActionResult> Download(
            long id,
            CancellationToken cancellationToken)
        {
            return await StreamDocument(id, download: true, cancellationToken);
        }

        private async Task<IActionResult> StreamDocument(
            long id,
            bool download,
            CancellationToken cancellationToken)
        {
            if (id <= 0)
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid Document ID.",
                    Data = null,
                    Errors = new List<string> { "Document ID must be greater than zero." }
                });

            try
            {
                var file = await _service.GetFileAsync(id, cancellationToken);
                if (file == null)
                    return NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Document or PDF file not found.",
                        Data = null,
                        Errors = new List<string> { "Document or PDF file not found." }
                    });

                return download
                    ? File(file.Value.Content, "application/pdf", file.Value.FileName, true)
                    : File(file.Value.Content, "application/pdf", true);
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
                _logger.LogError(ex, "Error streaming Document with ID {Id}.", id);
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "An unexpected error occurred while retrieving the PDF.",
                    Data = null,
                    Errors = new List<string> { "An unexpected error occurred." }
                });
            }
        }

        private static string GetSafeValidationMessage(string message)
        {
            var safeMessages = new[]
            {
                "Valid FolderId and ClientId are required.",
                "Valid DocumentFolderId and ClientId are required.",
                "Please select a PDF file.",
                "Maximum file size allowed is 10 MB.",
                "Invalid file name.",
                "Only PDF files are allowed.",
                "Document folder not found for this client.",
                "The selected file is not a valid PDF.",
                "Upload a replacement PDF when changing the client.",
                "The document folder is unavailable.",
                "The document file is unavailable."
            };

            return safeMessages.Contains(message, StringComparer.Ordinal)
                ? message
                : "The request could not be completed.";
        }
    }
}
