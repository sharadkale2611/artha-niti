
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArthaNiti.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Admin,SuperAdmin")]
    [Route("api/[controller]")]
    public class TaxGroupsController : ControllerBase
    {
        private readonly ITaxGroupService _service;
        private readonly ILogger<TaxGroupsController> _logger;

        public TaxGroupsController(
            ITaxGroupService service,
            ILogger<TaxGroupsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // GET: api/TaxGroups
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
                    message = "Tax groups retrieved successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving tax groups.");
                throw;
            }
        }

        // GET: api/TaxGroups/5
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
                    return NotFound(new
                    {
                        success = false,
                        message = "Tax group not found."
                    });

                return Ok(new
                {
                    success = true,
                    message = "Tax group retrieved successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error retrieving tax group {Id}.", id);
                throw;
            }
        }

        // POST: api/TaxGroups
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] TaxGroupCreateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.CreateAsync(
                    dto, cancellationToken);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.TaxGroupId },
                    new
                    {
                        success = true,
                        message = "Tax group created successfully.",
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
                _logger.LogError(ex, "Error creating tax group.");
                throw;
            }
        }

        // PUT: api/TaxGroups/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] TaxGroupUpdateDto dto,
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
                        message = "Tax group not found."
                    });

                return Ok(new
                {
                    success = true,
                    message = "Tax group updated successfully.",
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
                    "Error updating tax group {Id}.", id);
                throw;
            }
        }

        // DELETE: api/TaxGroups/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id,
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
                        message = "Tax group not found."
                    });

                return Ok(new
                {
                    success = true,
                    message = "Tax group deleted successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error deleting tax group {Id}.", id);
                throw;
            }
        }
    }
}
