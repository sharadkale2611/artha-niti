using System.Security.Claims;
using ArthaNiti.Application.DTOs.GSTReviews;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArthaNiti.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class GSTReviewsController : ControllerBase
{
    private readonly IGSTReviewService _service;

    public GSTReviewsController(IGSTReviewService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync(GetTenantId());
        return Ok(new { success = true, message = "GST reviews retrieved successfully.", data = result });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(GetTenantId(), id);
        if (result == null)
            return NotFound(new { success = false, message = "GST review not found." });
        return Ok(new { success = true, message = "GST review retrieved successfully.", data = result });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] GSTReviewRequestDto dto)
    {
        var result = await _service.CreateAsync(GetTenantId(), GetUserId(), dto);
        return CreatedAtAction(nameof(GetById), new { id = result.GSTReviewId },
            new { success = true, message = "GST review created successfully.", data = result });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] GSTReviewRequestDto dto)
    {
        var result = await _service.UpdateAsync(GetTenantId(), id, GetUserId(), dto);
        if (result == null)
            return NotFound(new { success = false, message = "GST review not found." });
        return Ok(new { success = true, message = "GST review updated successfully.", data = result });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(GetTenantId(), id, GetUserId());
        if (!result)
            return NotFound(new { success = false, message = "GST review not found." });
        return Ok(new { success = true, message = "GST review deleted successfully." });
    }

    private int GetTenantId()
    {
        var value = User.FindFirstValue("TenantId") ?? User.FindFirstValue("tenantId");
        return int.TryParse(value, out var id) && id > 0
            ? id
            : throw new UnauthorizedAccessException("Tenant ID not found in token.");
    }

    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException("User ID not found in token.");
    }
}
