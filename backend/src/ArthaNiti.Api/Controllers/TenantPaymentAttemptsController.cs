using ArthaNiti.Application.PaymentAttempts.DTOs;
using ArthaNiti.Application.PaymentAttempts.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ArthaNiti.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TenantPaymentAttemptsController : ControllerBase
{
    private readonly ITenantPaymentAttemptsService _service;

    public TenantPaymentAttemptsController(
        ITenantPaymentAttemptsService service)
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

        if (!int.TryParse(tenantClaim, out tenantId) ||
            tenantId <= 0)
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(userClaim))
            return false;

        currentUserId = userClaim;

        return true;
    }

    // CREATE
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] TenantPaymentAttemptsCreateDto dto)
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
                message = "Payment attempt created successfully.",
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
    public async Task<IActionResult> GetAll(
        [FromQuery] int? invoiceId)
    {
        if (!TryGetCurrentContext(out int tenantId, out _))
            return Unauthorized();

        var result = await _service.GetAllAsync(
            tenantId,
            invoiceId);

        return Ok(new
        {
            success = true,
            message = "Payment attempts fetched successfully.",
            data = result,
            errors = (object?)null
        });
    }

    // GET BY ID
    [HttpGet("{paymentAttemptId:int}")]
    public async Task<IActionResult> GetById(
        int paymentAttemptId)
    {
        if (!TryGetCurrentContext(out int tenantId, out _))
            return Unauthorized();

        var result = await _service.GetByIdAsync(
            tenantId,
            paymentAttemptId);

        if (result == null)
        {
            return NotFound(new
            {
                success = false,
                message = "Payment attempt not found.",
                data = (object?)null,
                errors = (object?)null
            });
        }

        return Ok(new
        {
            success = true,
            message = "Payment attempt fetched successfully.",
            data = result,
            errors = (object?)null
        });
    }

    // UPDATE
    [HttpPut("{paymentAttemptId:int}")]
    public async Task<IActionResult> Update(
        int paymentAttemptId,
        [FromBody] TenantPaymentAttemptsUpdateDto dto)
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
                paymentAttemptId,
                userId,
                dto);

            if (result == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Payment attempt not found.",
                    data = (object?)null,
                    errors = (object?)null
                });
            }

            return Ok(new
            {
                success = true,
                message = "Payment attempt updated successfully.",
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
    [HttpDelete("{paymentAttemptId:int}")]
    public async Task<IActionResult> Delete(
        int paymentAttemptId)
    {
        if (!TryGetCurrentContext(
            out int tenantId,
            out string userId))
        {
            return Unauthorized();
        }

        var result = await _service.DeleteAsync(
            tenantId,
            paymentAttemptId,
            userId);

        if (!result)
        {
            return NotFound(new
            {
                success = false,
                message = "Payment attempt not found.",
                data = (object?)null,
                errors = (object?)null
            });
        }

        return Ok(new
        {
            success = true,
            message = "Payment attempt deleted successfully.",
            data = (object?)null,
            errors = (object?)null
        });
    }
}