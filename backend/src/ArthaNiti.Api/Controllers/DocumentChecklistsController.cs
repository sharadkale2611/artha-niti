using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArthaNiti.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "SuperAdmin,Admin,User")]
    [Route("api/[controller]")]
    public class DocumentChecklistsController : ControllerBase
    {
        private readonly IDocumentChecklistService _service;
        private readonly ILogger<DocumentChecklistsController> _logger;

        public DocumentChecklistsController(
            IDocumentChecklistService service,
            ILogger<DocumentChecklistsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // GET: api/DocumentChecklists
        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.GetAllAsync(
                    cancellationToken);

                return Ok(new
                {
                    success = true,
                    message = "Document checklists retrieved successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving document checklists.");
                throw;
            }
        }

        // GET: api/DocumentChecklists/1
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
                        message = "Document checklist not found."
                    });

                return Ok(new
                {
                    success = true,
                    message = "Document checklist retrieved successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving checklist {Id}.", id);
                throw;
            }
        }

        // POST: api/DocumentChecklists
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] DocumentChecklistCreateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.CreateAsync(
                    dto, cancellationToken);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.DocumentChecklistId },
                    new
                    {
                        success = true,
                        message = "Document checklist created successfully.",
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
                    "Error creating document checklist.");
                throw;
            }
        }

        // PUT: api/DocumentChecklists/1
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] DocumentChecklistUpdateDto dto,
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
                        message = "Document checklist not found."
                    });

                return Ok(new
                {
                    success = true,
                    message = "Document checklist updated successfully.",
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
                    "Error updating checklist {Id}.", id);
                throw;
            }
        }

        // DELETE: api/DocumentChecklists/1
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
                        message = "Document checklist not found."
                    });

                return Ok(new
                {
                    success = true,
                    message = "Document checklist deleted successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error deleting checklist {Id}.", id);
                throw;
            }
        }

        // GET: api/DocumentChecklists/client/1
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
                    message = "Client checklists retrieved successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving client checklists.");
                throw;
            }
        }

        // GET: api/DocumentChecklists/service/1
        [HttpGet("service/{serviceId:long}")]
        public async Task<IActionResult> GetByServiceId(
            long serviceId,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.GetByServiceIdAsync(
                    serviceId, cancellationToken);

                return Ok(new
                {
                    success = true,
                    message = "Service checklists retrieved successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving service checklists.");
                throw;
            }
        }
    }
}