using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Payments.DTOs;
using ArthaNiti.Application.Payments.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ArthaNiti.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TenantPaymentsController : ControllerBase
{
    private readonly ITenantPaymentService _service;

    public TenantPaymentsController(ITenantPaymentService service)
    {
        _service = service;
    }

    private bool TryGetCurrentContext(
        out int tenantId,
        out string currentUserId)
    {
        tenantId = 0;
        currentUserId = string.Empty;

        var tenantClaim = User.FindFirst("TenantId")?.Value;

        var userClaim =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;

        if (!int.TryParse(tenantClaim, out tenantId) || tenantId <= 0)
            return false;

        if (string.IsNullOrWhiteSpace(userClaim))
            return false;

        currentUserId = userClaim;

        return true;
    }

    // CREATE
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] TenantPaymentCreateDto dto)
    {
        if (!TryGetCurrentContext(
            out int tenantId,
            out string userId))
        {
            return Unauthorized();
        }

        try
        {
            var result = await _service.CreateAsync(
                tenantId,
                userId,
                dto);

            return StatusCode(201, new
            {
                success = true,
                message = "Payment created successfully.",
                data = result,
                errors = (object?)null
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                success = false,
                message = ex.Message,
                data = (object?)null,
                errors = new[] { ex.Message }
            });
        }
    }

    // GET ALL
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        if (!TryGetCurrentContext(out int tenantId, out _))
            return Unauthorized();

        var result = await _service.GetAllAsync(tenantId);

        return Ok(new
        {
            success = true,
            message = "Payments fetched successfully.",
            data = result,
            errors = (object?)null
        });
    }

    // GET BY ID
    [HttpGet("{paymentId:int}")]
    public async Task<IActionResult> GetById(int paymentId)
    {
        if (!TryGetCurrentContext(out int tenantId, out _))
            return Unauthorized();

        var result = await _service.GetByIdAsync(
            tenantId,
            paymentId);

        if (result == null)
        {
            return NotFound(new
            {
                success = false,
                message = "Payment not found.",
                data = (object?)null,
                errors = (object?)null
            });
        }

        return Ok(new
        {
            success = true,
            message = "Payment fetched successfully.",
            data = result,
            errors = (object?)null
        });
    }

    // UPDATE
    [HttpPut("{paymentId:int}")]
    public async Task<IActionResult> Update(
        int paymentId,
        [FromBody] TenantPaymentUpdateDto dto)
    {
        if (!TryGetCurrentContext(
            out int tenantId,
            out string userId))
        {
            return Unauthorized();
        }

        try
        {
            var result = await _service.UpdateAsync(
                tenantId,
                paymentId,
                userId,
                dto);

            if (result == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Payment not found.",
                    data = (object?)null,
                    errors = (object?)null
                });
            }

            return Ok(new
            {
                success = true,
                message = "Payment updated successfully.",
                data = result,
                errors = (object?)null
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                success = false,
                message = ex.Message,
                data = (object?)null,
                errors = new[] { ex.Message }
            });
        }
    }

    // DELETE - SOFT DELETE
    [HttpDelete("{paymentId:int}")]
    public async Task<IActionResult> Delete(int paymentId)
    {
        if (!TryGetCurrentContext(
            out int tenantId,
            out string userId))
        {
            return Unauthorized();
        }

        var result = await _service.DeleteAsync(
            tenantId,
            paymentId,
            userId);

        if (!result)
        {
            return NotFound(new
            {
                success = false,
                message = "Payment not found.",
                data = (object?)null,
                errors = (object?)null
            });
        }

        return Ok(new
        {
            success = true,
            message = "Payment deleted successfully.",
            data = (object?)null,
            errors = (object?)null
        });
    }
}