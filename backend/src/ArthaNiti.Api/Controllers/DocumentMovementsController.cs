using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArthaNiti.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [Route("api/[controller]")]
    public class DocumentMovementsController : ControllerBase
    {
        private readonly IDocumentMovementService _service;
        private readonly ILogger<DocumentMovementsController> _logger;

        public DocumentMovementsController(
            IDocumentMovementService service,
            ILogger<DocumentMovementsController> logger)
        {
            _service = service;
            _logger = logger;
        }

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
                    message = "Document movements retrieved successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving document movements.");
                throw;
            }
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(
            long id,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.GetByIdAsync(
                    id, cancellationToken);

                if (result == null)
                    return NotFound(new
                    {
                        success = false,
                        message = "Document movement not found."
                    });

                return Ok(new
                {
                    success = true,
                    message = "Document movement retrieved successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving document movement {Id}.", id);
                throw;
            }
        }

        [HttpGet("document/{documentId:long}")]
        public async Task<IActionResult> GetByDocumentId(
            long documentId,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.GetByDocumentIdAsync(
                    documentId, cancellationToken);
                return Ok(new
                {
                    success = true,
                    message = "Document movements retrieved successfully.",
                    data = result
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving movements for document {DocumentId}.",
                    documentId);
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] DocumentMovementCreateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.CreateAsync(dto, cancellationToken);
                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.DocumentMovementId },
                    new
                    {
                        success = true,
                        message = "Document movement created successfully.",
                        data = result
                    });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating document movement.");
                throw;
            }
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] DocumentMovementUpdateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.UpdateAsync(
                    id, dto, cancellationToken);

                if (result == null)
                    return NotFound(new
                    {
                        success = false,
                        message = "Document movement not found."
                    });

                return Ok(new
                {
                    success = true,
                    message = "Document movement updated successfully.",
                    data = result
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error updating document movement {Id}.", id);
                throw;
            }
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(
            long id,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.DeleteAsync(id, cancellationToken);

                if (!result)
                    return NotFound(new
                    {
                        success = false,
                        message = "Document movement not found."
                    });

                return Ok(new
                {
                    success = true,
                    message = "Document movement deleted successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error deleting document movement {Id}.", id);
                throw;
            }
        }
    }
}
