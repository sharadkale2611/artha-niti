
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.TaxGroupDetails.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ArthaNiti.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TaxGroupDetailsController : ControllerBase
{
    private readonly ITaxGroupDetailService _service;

    public TaxGroupDetailsController(ITaxGroupDetailService service)
    {
        _service = service;
    }

    private int GetTenantId()
    {
        var value = User.FindFirst("TenantId")?.Value
                    ?? User.FindFirst("tenantId")?.Value;

        return int.TryParse(value, out var id) ? id : 0;
    }

    private string? GetUserId()
    {
        return User.FindFirst(ClaimTypes.NameIdentifier)?.Value
               ?? User.FindFirst("sub")?.Value;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? taxGroupId)
    {
        var tenantId = GetTenantId();
        if (tenantId <= 0) return Unauthorized();

        return Ok(await _service.GetAllAsync(tenantId, taxGroupId));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var tenantId = GetTenantId();
        if (tenantId <= 0) return Unauthorized();

        var result = await _service.GetByIdAsync(id, tenantId);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(TaxGroupDetailCreateDto dto)
    {
        var tenantId = GetTenantId();
        if (tenantId <= 0) return Unauthorized();

        try
        {
            var result = await _service.CreateAsync(
                dto, tenantId, GetUserId());

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.TaxGroupDetailId },
                result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, TaxGroupDetailUpdateDto dto)
    {
        var tenantId = GetTenantId();
        if (tenantId <= 0) return Unauthorized();

        try
        {
            var result = await _service.UpdateAsync(
                id, dto, tenantId, GetUserId());

            return result == null ? NotFound() : Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var tenantId = GetTenantId();
        if (tenantId <= 0) return Unauthorized();

        var deleted = await _service.DeleteAsync(
            id, tenantId, GetUserId());

        return deleted
            ? Ok(new { message = "Tax group detail deleted successfully." })
            : NotFound();
    }
}
