
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArthaNiti.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TenantManagementController : ControllerBase
{
    private readonly ITenantManagementService _service;

    public TenantManagementController(ITenantManagementService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var result = await _service.GetAllAsync(cancellationToken);

        return Ok(new
        {
            success = true,
            message = "Tenant management records retrieved successfully.",
            data = result,
            errors = (object?)null
        });
    }

    [HttpGet("{tenantId:int}")]
    public async Task<IActionResult> GetById(
        int tenantId,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetByIdAsync(
            tenantId,
            cancellationToken);

        if (result == null)
        {
            return NotFound(new
            {
                success = false,
                message = "Tenant not found.",
                data = (object?)null,
                errors = new[] { "Tenant record not found." }
            });
        }

        return Ok(new
        {
            success = true,
            message = "Tenant management record retrieved successfully.",
            data = result,
            errors = (object?)null
        });
    }
}
