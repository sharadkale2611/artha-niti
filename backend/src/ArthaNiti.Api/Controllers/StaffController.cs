using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ArthaNiti.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffController : ControllerBase
    {
        private readonly IStaffService _service;

        public StaffController(IStaffService service)
        {
            _service = service;
        }

        private string? CurrentUserId =>
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        // GET ALL
        // GET: api/Staff
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        // GET BY TENANT
        // GET: api/Staff/tenant/1
        [HttpGet("tenant/{tenantId:int}")]
        public async Task<IActionResult> GetByTenantId(int tenantId)
        {
            var result = await _service.GetByTenantIdAsync(tenantId);
            return Ok(result);
        }

        // GET BY ID
        // GET: api/Staff/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result == null)
                return NotFound(new { message = "Staff not found." });

            return Ok(result);
        }

        // CREATE
        // POST: api/Staff
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] StaffCreateDto dto)
        {
            try
            {
                var result = await _service.CreateAsync(dto, CurrentUserId);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.StaffId },
                    result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // UPDATE
        // PUT: api/Staff/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] StaffUpdateDto dto)
        {
            try
            {
                var result = await _service.UpdateAsync(id, dto, CurrentUserId);

                if (result == null)
                    return NotFound(new { message = "Staff not found." });

                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE
        // DELETE: api/Staff/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id, CurrentUserId);

            if (!result)
                return NotFound(new { message = "Staff not found." });

            return Ok(new
            {
                message = "Staff deleted successfully."
            });
        }
    }
}
