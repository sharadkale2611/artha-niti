
using System.Security.Claims;
using ArthaNiti.Application.TaxRates.DTOs;
using ArthaNiti.Application.TaxRates.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArthaNiti.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class TaxRatesController : ControllerBase
{
    private readonly ITaxRateService _taxRateService;

    public TaxRatesController(ITaxRateService taxRateService)
    {
        _taxRateService = taxRateService;
    }

    // CREATE
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] TaxRateCreateDto dto)
    {
        int tenantId = GetTenantId();

        string currentUserId = GetCurrentUserId();

        var result = await _taxRateService.CreateAsync(
            tenantId,
            currentUserId,
            dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.TaxRateId },
            result);
    }

    // GET ALL
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        int tenantId = GetTenantId();

        var result = await _taxRateService.GetAllAsync(
            tenantId);

        return Ok(result);
    }

    // GET BY ID
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        int tenantId = GetTenantId();

        var result = await _taxRateService.GetByIdAsync(
            id,
            tenantId);

        if (result == null)
            return NotFound(new
            {
                message = "Tax rate not found."
            });

        return Ok(result);
    }

    // UPDATE
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] TaxRateUpdateDto dto)
    {
        int tenantId = GetTenantId();

        string currentUserId = GetCurrentUserId();

        var result = await _taxRateService.UpdateAsync(
            id,
            tenantId,
            currentUserId,
            dto);

        if (result == null)
            return NotFound(new
            {
                message = "Tax rate not found."
            });

        return Ok(result);
    }

    // DELETE (SOFT DELETE)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        int tenantId = GetTenantId();

        string currentUserId = GetCurrentUserId();

        bool result = await _taxRateService.DeleteAsync(
            id,
            tenantId,
            currentUserId);

        if (!result)
            return NotFound(new
            {
                message = "Tax rate not found."
            });

        return Ok(new
        {
            message = "Tax rate deleted successfully."
        });
    }

    // CURRENT TENANT ID
    private int GetTenantId()
    {
        var tenantId =
            User.FindFirstValue("TenantId") ??
            User.FindFirstValue("tenantId");

        if (!int.TryParse(tenantId, out int id) || id <= 0)
            throw new UnauthorizedAccessException(
                "Tenant ID not found in token.");

        return id;
    }

    // CURRENT USER ID
    private string GetCurrentUserId()
    {
        var userId =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (string.IsNullOrWhiteSpace(userId))
            throw new UnauthorizedAccessException(
                "User ID not found in token.");

        return userId;
    }
}
