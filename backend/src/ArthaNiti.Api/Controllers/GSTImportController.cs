
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ArthaNiti.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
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

        // GET ALL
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
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new
                {
                    Success = false,
                    Message = "Unauthorized."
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

        // GET BY ID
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
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new
                {
                    Success = false,
                    Message = "Unauthorized."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving GST Import {Id}.", id);

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while retrieving GST Import."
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
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new
                {
                    Success = false,
                    Message = "Unauthorized."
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

        // CREATE / FILE UPLOAD
        [HttpPost]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(11 * 1024 * 1024)]
        public async Task<IActionResult> Create(
            [FromForm] GSTImportCreateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                if (dto == null)
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Invalid GST Import upload request."
                    });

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
                        Message = "GST Import file uploaded successfully.",
                        Data = result
                    });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new
                {
                    Success = false,
                    Message = "Unauthorized."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading GST Import file.");

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while uploading GST Import file."
                });
            }
        }

        // UPDATE / FILE REPLACEMENT
        [HttpPut("{id:int}")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(11 * 1024 * 1024)]
        public async Task<IActionResult> Update(
            int id,
            [FromForm] GSTImportUpdateDto dto,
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

                if (dto == null)
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Invalid request."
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
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new
                {
                    Success = false,
                    Message = "Unauthorized."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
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

        // DELETE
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
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new
                {
                    Success = false,
                    Message = "Unauthorized."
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

        // PREVIEW FILE
        [HttpGet("{id:int}/preview")]
        public async Task<IActionResult> Preview(
            int id,
            CancellationToken cancellationToken)
        {
            return await StreamGSTImportFile(
                id, false, cancellationToken);
        }

        // DOWNLOAD FILE
        [HttpGet("{id:int}/download")]
        public async Task<IActionResult> Download(
            int id,
            CancellationToken cancellationToken)
        {
            return await StreamGSTImportFile(
                id, true, cancellationToken);
        }

        // GET TABULAR FILE DATA AS JSON
        [HttpGet("{id:int}/data")]
        public async Task<IActionResult> GetData(
            int id,
            CancellationToken cancellationToken)
        {
            if (id <= 0)
                return BadRequest(new
                {
                    Success = false,
                    Message = "Invalid GST Import ID."
                });

            try
            {
                var data = await _gstImportService.GetDataAsync(
                    id, cancellationToken);

                if (data == null)
                    return NotFound(new
                    {
                        Success = false,
                        Message = "GST Import file not found."
                    });

                return Content(data, "application/json; charset=utf-8");
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new
                {
                    Success = false,
                    Message = "Unauthorized."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error reading GST Import file data {Id}.", id);

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while reading GST Import file data."
                });
            }
        }

        // STREAM FILE
        private async Task<IActionResult> StreamGSTImportFile(
            int id,
            bool download,
            CancellationToken cancellationToken)
        {
            if (id <= 0)
                return BadRequest(new
                {
                    Success = false,
                    Message = "Invalid GST Import ID."
                });

            try
            {
                var file = await _gstImportService.GetFileAsync(
                    id, cancellationToken);

                if (file == null)
                    return NotFound(new
                    {
                        Success = false,
                        Message = "GST Import file not found."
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
                        enableRangeProcessing: true);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new
                {
                    Success = false,
                    Message = "Unauthorized."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error streaming GST Import file {Id}.", id);

                return StatusCode(500, new
                {
                    Success = false,
                    Message = "An error occurred while retrieving GST Import file."
                });
            }
        }

        // FILE CONTENT TYPE
        private static string GetContentType(string fileName)
        {
            var extension = System.IO.Path.GetExtension(fileName)
                .ToLowerInvariant();

            return extension switch
            {
                ".pdf" => "application/pdf",

                ".xlsx" =>
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",

                ".xls" => "application/vnd.ms-excel",

                ".csv" => "text/csv",

                _ => "application/octet-stream"
            };
        }
    }
}
