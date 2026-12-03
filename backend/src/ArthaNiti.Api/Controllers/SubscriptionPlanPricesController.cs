using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ArthaNiti.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubscriptionPlanPricesController : ControllerBase
{
    private readonly ISubscriptionPlanPriceService _service;

    public SubscriptionPlanPricesController(
        ISubscriptionPlanPriceService service)
    {
        _service = service;
    }

    private string? CurrentUserId =>
        User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

    // =========================================================
    // GET ALL
    // GET: api/SubscriptionPlanPrices
    // =========================================================
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    // =========================================================
    // GET BY PLAN ID
    // GET: api/SubscriptionPlanPrices/plan/1
    // =========================================================
    [HttpGet("plan/{subscriptionPlanId:int}")]
    public async Task<IActionResult> GetByPlanId(int subscriptionPlanId)
    {
        try
        {
            var result = await _service.GetByPlanIdAsync(subscriptionPlanId);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // =========================================================
    // GET BY ID
    // GET: api/SubscriptionPlanPrices/1
    // =========================================================
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);

        if (result == null)
            return NotFound(new { message = "Subscription plan price not found." });

        return Ok(result);
    }

    // =========================================================
    // CREATE
    // POST: api/SubscriptionPlanPrices
    // =========================================================
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] SubscriptionPlanPriceCreateDto dto)
    {
        try
        {
            var result = await _service.CreateAsync(dto, CurrentUserId);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.SubscriptionPlanPriceId },
                result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // =========================================================
    // UPDATE
    // PUT: api/SubscriptionPlanPrices/1
    // =========================================================
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] SubscriptionPlanPriceUpdateDto dto)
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

    // =========================================================
    // DELETE
    // DELETE: api/SubscriptionPlanPrices/1
    // =========================================================
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id, CurrentUserId);

        if (!result)
            return NotFound(new { message = "Subscription plan price not found." });

        return Ok(new { message = "Subscription plan price deleted successfully." });
    }
}