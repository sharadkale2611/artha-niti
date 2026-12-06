using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ArthaNiti.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "SuperAdmin")]
    [Route("api/[controller]")]
    public class TenantOnboardingController : ControllerBase
    {
        private readonly ITenantOnboardingService _service;

        public TenantOnboardingController(
            ITenantOnboardingService service)
        {
            _service = service;
        }

        // ==========================================
        // POST
        // ==========================================

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] TenantOnboardingCreateDto dto,
            CancellationToken cancellationToken)
        {
            var tenantId = await _service.CreateAsync(
                dto,
                cancellationToken);

            return StatusCode(StatusCodes.Status201Created, new
            {
                success = true,
                message = "Tenant onboarding completed successfully.",
                data = new { tenantId }
            });
        }

        // ==========================================
        // GET ALL
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            var result = await _service.GetAllAsync(
                cancellationToken);

            return Ok(new
            {
                success = true,
                message = "Tenant details retrieved successfully.",
                data = result
            });
        }

        // ==========================================
        // GET BY TENANT ID
        // ==========================================

        [HttpGet("{tenantId:int}")]
        public async Task<IActionResult> GetById(
            int tenantId,
            CancellationToken cancellationToken)
        {
            var result = await _service.GetByIdAsync(
                tenantId,
                cancellationToken);

            if (result is null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Tenant not found.",
                    data = (object?)null
                });
            }

            return Ok(new
            {
                success = true,
                message = "Tenant details retrieved successfully.",
                data = result
            });
        }

        // ==========================================
        // PUT
        // ==========================================

        [HttpPut("{tenantId:int}")]
        public async Task<IActionResult> Update(
            int tenantId,
            [FromBody] TenantOnboardingUpdateDto dto,
            CancellationToken cancellationToken)
        {
            var result = await _service.UpdateAsync(
                tenantId,
                dto,
                cancellationToken);

            if (!result)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Tenant not found.",
                    data = (object?)null
                });
            }

            return Ok(new
            {
                success = true,
                message = "Tenant onboarding updated successfully.",
                data = new { tenantId }
            });
        }
    }
}