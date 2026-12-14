
using System.Security.Claims;
using ArthaNiti.Application.TenantInvoices.DTOs;
using ArthaNiti.Application.TenantInvoices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArthaNiti.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class TenantInvoicesController : ControllerBase
{
    private readonly ITenantInvoiceService _invoiceService;

    public TenantInvoicesController(
        ITenantInvoiceService invoiceService)
    {
        _invoiceService = invoiceService;
    }

    // CREATE
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] TenantInvoiceCreateDto dto)
    {
        string currentUserId = GetCurrentUserId();

        var result = await _invoiceService.CreateAsync(
            currentUserId,
            dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.InvoiceId },
            result);
    }

    // GET ALL
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _invoiceService.GetAllAsync();

        return Ok(result);
    }

    // GET BY ID
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _invoiceService.GetByIdAsync(id);

        if (result == null)
        {
            return NotFound(new
            {
                message = "Tenant invoice not found."
            });
        }

        return Ok(result);
    }

    // UPDATE
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] TenantInvoiceUpdateDto dto)
    {
        string currentUserId = GetCurrentUserId();

        var result = await _invoiceService.UpdateAsync(
            id,
            currentUserId,
            dto);

        if (result == null)
        {
            return NotFound(new
            {
                message = "Tenant invoice not found."
            });
        }

        return Ok(result);
    }

    // DELETE
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        string currentUserId = GetCurrentUserId();

        bool result = await _invoiceService.DeleteAsync(
            id,
            currentUserId);

        if (!result)
        {
            return NotFound(new
            {
                message = "Tenant invoice not found."
            });
        }

        return Ok(new
        {
            message = "Tenant invoice deleted successfully."
        });
    }

    // CURRENT USER ID
    private string GetCurrentUserId()
    {
        var userId =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new UnauthorizedAccessException(
                "User ID not found in token.");
        }

        return userId;
    }
}
