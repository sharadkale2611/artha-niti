using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ArthaNiti.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubscriptionPlanFeaturesController : ControllerBase
{
    private readonly ISubscriptionPlanFeatureService _service;

    public SubscriptionPlanFeaturesController(
        ISubscriptionPlanFeatureService service)
    {
        _service = service;
    }

    private string? CurrentUserId =>
        User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

    // GET ALL
    // GET: api/SubscriptionPlanFeatures
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    // GET BY PLAN
    // GET: api/SubscriptionPlanFeatures/plan/1
    [HttpGet("plan/{planId:int}")]
    public async Task<IActionResult> GetByPlanId(int planId)
    {
        try
        {
            var result = await _service.GetByPlanIdAsync(planId);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET BY ID
    // GET: api/SubscriptionPlanFeatures/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);

        if (result == null)
            return NotFound(new { message = "Subscription plan feature not found." });

        return Ok(result);
    }

    // CREATE
    // POST: api/SubscriptionPlanFeatures
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] SubscriptionPlanFeatureCreateDto dto)
    {
        try
        {
            var result = await _service.CreateAsync(dto, CurrentUserId);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.SubscriptionPlanFeatureId },
                result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // UPDATE
    // PUT: api/SubscriptionPlanFeatures/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] SubscriptionPlanFeatureUpdateDto dto)
    {
        try
        {
            var result = await _service.UpdateAsync(id, dto, CurrentUserId);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // DELETE
    // DELETE: api/SubscriptionPlanFeatures/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id, CurrentUserId);

        if (!result)
            return NotFound(new { message = "Subscription plan feature not found." });

        return Ok(new
        {
            message = "Subscription plan feature deleted successfully."
        });
    }
}