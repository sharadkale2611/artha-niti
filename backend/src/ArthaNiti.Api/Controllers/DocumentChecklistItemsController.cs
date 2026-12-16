using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArthaNiti.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [Route("api/[controller]")]
    public class DocumentChecklistItemsController : ControllerBase
    {
        private readonly IDocumentChecklistItemService _service;
        private readonly ILogger<DocumentChecklistItemsController> _logger;

        public DocumentChecklistItemsController(
            IDocumentChecklistItemService service,
            ILogger<DocumentChecklistItemsController> logger)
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
                    message = "Document checklist items retrieved successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving document checklist items.");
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
                        message = "Document checklist item not found."
                    });

                return Ok(new
                {
                    success = true,
                    message = "Document checklist item retrieved successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving document checklist item {Id}.", id);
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
                    message = "Checklist items retrieved successfully.",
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
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving items for checklist {ChecklistId}.",
                    checklistId);
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] DocumentChecklistItemCreateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.CreateAsync(
                    dto, cancellationToken);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.DocumentChecklistItemId },
                    new
                    {
                        success = true,
                        message = "Document checklist item created successfully.",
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
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error creating document checklist item.");
                throw;
            }
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] DocumentChecklistItemUpdateDto dto,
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
                        message = "Document checklist item not found."
                    });

                return Ok(new
                {
                    success = true,
                    message = "Document checklist item updated successfully.",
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
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error updating document checklist item {Id}.", id);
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
                var result = await _service.DeleteAsync(
                    id, cancellationToken);

                if (!result)
                    return NotFound(new
                    {
                        success = false,
                        message = "Document checklist item not found."
                    });

                return Ok(new
                {
                    success = true,
                    message = "Document checklist item deleted successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error deleting document checklist item {Id}.", id);
                throw;
            }
        }
    }
}
