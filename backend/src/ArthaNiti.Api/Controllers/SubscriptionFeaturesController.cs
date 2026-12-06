
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ArthaNiti.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubscriptionFeaturesController : ControllerBase
{
    private readonly ISubscriptionFeatureService _service;

    public SubscriptionFeaturesController(
        ISubscriptionFeatureService service)
    {
        _service = service;
    }

    // GET: api/SubscriptionFeatures
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    // GET: api/SubscriptionFeatures/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);

        if (result == null)
            return NotFound(new { message = "Subscription feature not found." });

        return Ok(result);
    }

    // POST: api/SubscriptionFeatures
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] SubscriptionFeatureCreateDto dto)
    {
        try
        {
            var createdBy = User.Identity?.Name;

            var result = await _service.CreateAsync(dto, createdBy);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.SubscriptionFeatureId },
                result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // PUT: api/SubscriptionFeatures/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] SubscriptionFeatureUpdateDto dto)
    {
        try
        {
            var updatedBy = User.Identity?.Name;

            var result = await _service.UpdateAsync(
                id, dto, updatedBy);

            if (result == null)
                return NotFound(new { message = "Subscription feature not found." });

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // DELETE: api/SubscriptionFeatures/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deletedBy = User.Identity?.Name;

            var result = await _service.DeleteAsync(id, deletedBy);

            if (!result)
                return NotFound(new { message = "Subscription feature not found." });

            return Ok(new { message = "Subscription feature deleted successfully." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
