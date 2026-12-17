using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArthaNiti.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [Route("api/[controller]")]
    public class DocumentRequestsController : ControllerBase
    {
        private readonly IDocumentRequestService _service;
        private readonly ILogger<DocumentRequestsController> _logger;

        public DocumentRequestsController(
            IDocumentRequestService service,
            ILogger<DocumentRequestsController> logger)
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
                    message = "Document requests retrieved successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving document requests.");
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
                        message = "Document request not found."
                    });

                return Ok(new
                {
                    success = true,
                    message = "Document request retrieved successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving document request {Id}.", id);
                throw;
            }
        }

        [HttpGet("client/{clientId:long}")]
        public async Task<IActionResult> GetByClientId(
            long clientId,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.GetByClientIdAsync(
                    clientId, cancellationToken);
                return Ok(new
                {
                    success = true,
                    message = "Client document requests retrieved successfully.",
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
                    "Error retrieving requests for client {ClientId}.",
                    clientId);
                throw;
            }
        }

        [HttpGet("checklist/{checklistId:long}")]
        public async Task<IActionResult> GetByChecklistId(
            long checklistId,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.GetByChecklistIdAsync(
                    checklistId, cancellationToken);
                return Ok(new
                {
                    success = true,
                    message = "Checklist document requests retrieved successfully.",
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
                    "Error retrieving requests for checklist {ChecklistId}.",
                    checklistId);
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] DocumentRequestCreateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.CreateAsync(dto, cancellationToken);
                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.DocumentRequestId },
                    new
                    {
                        success = true,
                        message = "Document request created successfully.",
                        data = result
                    });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating document request.");
                throw;
            }
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] DocumentRequestUpdateDto dto,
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
                        message = "Document request not found."
                    });

                return Ok(new
                {
                    success = true,
                    message = "Document request updated successfully.",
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
                    "Error updating document request {Id}.", id);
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
                        message = "Document request not found."
                    });

                return Ok(new
                {
                    success = true,
                    message = "Document request deleted successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error deleting document request {Id}.", id);
                throw;
            }
        }
    }
}
