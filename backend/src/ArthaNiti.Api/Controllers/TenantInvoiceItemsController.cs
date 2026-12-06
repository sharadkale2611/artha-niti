
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.InvoiceItems.DTOs;
using ArthaNiti.Application.InvoiceItems.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ArthaNiti.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class TenantInvoiceItemsController : ControllerBase
{
    private readonly ITenantInvoiceItemService _service;

    public TenantInvoiceItemsController(
        ITenantInvoiceItemService service)
    {
        _service = service;
    }

    private string? UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.FindFirstValue("sub");

    private IActionResult SuccessResponse<T>(
        T data, string message, int statusCode = 200)
    {
        return StatusCode(statusCode, new ApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = data,
            Errors = []
        });
    }

    private IActionResult ErrorResponse(
        string message, int statusCode = 400)
    {
        return StatusCode(statusCode, new ApiResponse<object>
        {
            Success = false,
            Message = message,
            Data = null,
            Errors = [message]
        });
    }

    // GET: api/TenantInvoiceItems
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int? tenantId,
        [FromQuery] int? invoiceId)
    {
        var result = await _service.GetAllAsync(tenantId, invoiceId);

        return SuccessResponse(
            result,
            "Invoice items retrieved successfully.");
    }

    // GET: api/TenantInvoiceItems/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);

        if (result == null)
            return ErrorResponse("Invoice item not found.", 404);

        return SuccessResponse(
            result,
            "Invoice item retrieved successfully.");
    }

    // GET: api/TenantInvoiceItems/invoice/1
    [HttpGet("invoice/{invoiceId:int}")]
    public async Task<IActionResult> GetByInvoiceId(int invoiceId)
    {
        var result = await _service.GetByInvoiceIdAsync(invoiceId);

        return SuccessResponse(
            result,
            "Invoice items retrieved successfully.");
    }

    // POST: api/TenantInvoiceItems
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateTenantInvoiceItemDto dto)
    {
        try
        {
            var result = await _service.CreateAsync(dto, UserId);

            return SuccessResponse(
                result,
                "Invoice item created successfully.",
                201);
        }
        catch (InvalidOperationException ex)
        {
            return ErrorResponse(ex.Message);
        }
    }

    // PUT: api/TenantInvoiceItems/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateTenantInvoiceItemDto dto)
    {
        try
        {
            var result = await _service.UpdateAsync(id, dto, UserId);

            if (!result)
                return ErrorResponse("Invoice item not found.", 404);

            return SuccessResponse(
                true,
                "Invoice item updated successfully.");
        }
        catch (InvalidOperationException ex)
        {
            return ErrorResponse(ex.Message);
        }
    }

    // DELETE: api/TenantInvoiceItems/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id, UserId);

        if (!result)
            return ErrorResponse("Invoice item not found.", 404);

        return SuccessResponse(
            true,
            "Invoice item deleted successfully.");
    }
}
