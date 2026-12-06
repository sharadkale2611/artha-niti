
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArthaNiti.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubscriptionPlansController : ControllerBase
{
    private readonly ISubscriptionPlanService _service;

    public SubscriptionPlansController(ISubscriptionPlanService service)
    {
        _service = service;
    }

    // GET: api/SubscriptionPlans
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    // GET: api/SubscriptionPlans/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);

        if (result == null)
            return NotFound(new { message = "Subscription plan not found." });

        return Ok(result);
    }

    // POST: api/SubscriptionPlans
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] SubscriptionPlanCreateDto dto)
    {
        try
        {
            var createdBy = User.Identity?.Name;

            var result = await _service.CreateAsync(dto, createdBy);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.SubscriptionPlanId },
                result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // PUT: api/SubscriptionPlans/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] SubscriptionPlanUpdateDto dto)
    {
        try
        {
            var updatedBy = User.Identity?.Name;

            var result = await _service.UpdateAsync(
                id, dto, updatedBy);

            if (result == null)
                return NotFound(new { message = "Subscription plan not found." });

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // DELETE: api/SubscriptionPlans/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deletedBy = User.Identity?.Name;

            var result = await _service.DeleteAsync(id, deletedBy);

            if (!result)
                return NotFound(new { message = "Subscription plan not found." });

            return Ok(new { message = "Subscription plan deleted successfully." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET: api/SubscriptionPlans/onboarding

    [HttpGet("onboarding")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> GetOnboardingPlans(
        CancellationToken cancellationToken)
    {
        var result = await _service
            .GetOnboardingPlansAsync(cancellationToken);

        return Ok(result);
    }
}
