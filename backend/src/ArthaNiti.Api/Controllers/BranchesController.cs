
using System.Security.Claims;
using ArthaNiti.Application.Branches.DTOs;
using ArthaNiti.Application.Branches.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArthaNiti.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class BranchesController : ControllerBase
{
    private readonly IBranchService _branchService;

    public BranchesController(IBranchService branchService)
    {
        _branchService = branchService;
    }

    // CREATE
    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Create(
        [FromForm] BranchCreateDto dto)
    {
        int tenantId = GetTenantId();

        string currentUserId = GetCurrentUserId();

        var result = await _branchService.CreateAsync(
            tenantId,
            currentUserId,
            dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.BranchId },
            result);
    }

    // GET ALL
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        int tenantId = GetTenantId();

        var result = await _branchService.GetAllAsync(tenantId);

        return Ok(result);
    }

    // GET BY ID
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        int tenantId = GetTenantId();

        var result = await _branchService.GetByIdAsync(
            id,
            tenantId);

        if (result == null)
            return NotFound(new { message = "Branch not found." });

        return Ok(result);
    }

    // UPDATE
    [HttpPut("{id:int}")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Update(
        int id,
        [FromForm] BranchUpdateDto dto)
    {
        int tenantId = GetTenantId();

        string currentUserId = GetCurrentUserId();

        var result = await _branchService.UpdateAsync(
            id,
            tenantId,
            currentUserId,
            dto);

        if (result == null)
            return NotFound(new { message = "Branch not found." });

        return Ok(result);
    }

    // DELETE (SOFT DELETE)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        int tenantId = GetTenantId();

        string currentUserId = GetCurrentUserId();

        bool result = await _branchService.DeleteAsync(
            id,
            tenantId,
            currentUserId);

        if (!result)
            return NotFound(new { message = "Branch not found." });

        return Ok(new
        {
            message = "Branch deleted successfully."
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
