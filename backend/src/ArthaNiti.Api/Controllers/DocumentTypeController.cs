
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ArthaNiti.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentTypesController : ControllerBase
    {
        private readonly IDocumentTypeService _service;
        private readonly ILogger<DocumentTypesController> _logger;

        public DocumentTypesController(
            IDocumentTypeService service,
            ILogger<DocumentTypesController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // GET: api/DocumentTypes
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
                    message = "Document types retrieved successfully.",
                    data = result,
                    errors = (object?)null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving document types.");

                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while retrieving document types.",
                    data = (object?)null,
                    errors = new[] { ex.Message }
                });
            }
        }

        // GET: api/DocumentTypes/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(
            int id,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.GetByIdAsync(
                    id, cancellationToken);

                if (result == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Document type not found.",
                        data = (object?)null,
                        errors = new[] { "Document type not found." }
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Document type retrieved successfully.",
                    data = result,
                    errors = (object?)null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving document type {Id}.", id);

                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while retrieving document type.",
                    data = (object?)null,
                    errors = new[] { ex.Message }
                });
            }
        }

        // POST: api/DocumentTypes
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] DocumentTypeCreateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.CreateAsync(
                    dto, cancellationToken);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.DocumentTypeId },
                    new
                    {
                        success = true,
                        message = "Document type created successfully.",
                        data = result,
                        errors = (object?)null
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
                _logger.LogError(ex, "Error creating document type.");

                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while creating document type.",
                    data = (object?)null,
                    errors = new[] { ex.Message }
                });
            }
        }

        // PUT: api/DocumentTypes/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] DocumentTypeUpdateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.UpdateAsync(
                    id, dto, cancellationToken);

                if (result == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Document type not found.",
                        data = (object?)null,
                        errors = new[] { "Document type not found." }
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Document type updated successfully.",
                    data = result,
                    errors = (object?)null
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
                _logger.LogError(ex, "Error updating document type {Id}.", id);

                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while updating document type.",
                    data = (object?)null,
                    errors = new[] { ex.Message }
                });
            }
        }

        // PATCH: api/DocumentTypes/1/status?isActive=true
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            [FromQuery] bool isActive,
            CancellationToken cancellationToken)
        {
            try
            {
                bool result = await _service.UpdateStatusAsync(
                    id, isActive, cancellationToken);

                if (!result)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Document type not found.",
                        data = (object?)null,
                        errors = new[] { "Document type not found." }
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Document type status updated successfully.",
                    data = result,
                    errors = (object?)null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating document type status {Id}.", id);

                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while updating document type status.",
                    data = (object?)null,
                    errors = new[] { ex.Message }
                });
            }
        }

        // DELETE: api/DocumentTypes/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id,
            CancellationToken cancellationToken)
        {
            try
            {
                bool result = await _service.DeleteAsync(
                    id, cancellationToken);

                if (!result)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Document type not found.",
                        data = (object?)null,
                        errors = new[] { "Document type not found." }
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Document type deleted successfully.",
                    data = result,
                    errors = (object?)null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting document type {Id}.", id);

                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while deleting document type.",
                    data = (object?)null,
                    errors = new[] { ex.Message }
                });
            }
        }
    }
}
