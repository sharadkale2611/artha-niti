using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ArthaNiti.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TenantSubscriptionsController : ControllerBase
{
    private readonly ITenantSubscriptionService _service;

    public TenantSubscriptionsController(
        ITenantSubscriptionService service)
    {
        _service = service;
    }

    private string? CurrentUserId =>
        User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

    // =========================================================
    // GET ALL
    // GET: api/TenantSubscriptions
    // =========================================================
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    // =========================================================
    // GET BY TENANT
    // GET: api/TenantSubscriptions/tenant/1
    // =========================================================
    [HttpGet("tenant/{tenantId:int}")]
    public async Task<IActionResult> GetByTenantId(int tenantId)
    {
        try
        {
            var result = await _service.GetByTenantIdAsync(tenantId);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // =========================================================
    // GET BY ID
    // GET: api/TenantSubscriptions/1
    // =========================================================
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);

        if (result == null)
            return NotFound(new { message = "Tenant subscription not found." });

        return Ok(result);
    }

    // =========================================================
    // CREATE
    // POST: api/TenantSubscriptions
    // =========================================================
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] TenantSubscriptionCreateDto dto)
    {
        try
        {
            var result = await _service.CreateAsync(dto, CurrentUserId);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.TenantSubscriptionId },
                result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // =========================================================
    // UPDATE
    // PUT: api/TenantSubscriptions/1
    // =========================================================
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] TenantSubscriptionUpdateDto dto)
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
    // DELETE: api/TenantSubscriptions/1
    // =========================================================
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id, CurrentUserId);

        if (!result)
            return NotFound(new { message = "Tenant subscription not found." });

        return Ok(new
        {
            message = "Tenant subscription deleted successfully."
        });
    }
}