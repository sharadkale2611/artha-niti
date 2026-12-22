
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.DTOs.GSTTransactions;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ArthaNitiApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GSTTransactionsController : ControllerBase
    {
        private readonly IGSTTransactionService _service;

        public GSTTransactionsController(
            IGSTTransactionService service)
        {
            _service = service;
        }

        // GET TENANT ID FROM JWT
        private int GetTenantId()
        {
            var tenantId = User.FindFirst("TenantId")?.Value;

            if (!int.TryParse(tenantId, out int id) || id <= 0)
            {
                throw new UnauthorizedAccessException(
                    "Invalid tenant.");
            }

            return id;
        }

        // GET USER ID FROM JWT
        private string GetUserId()
        {
            return User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("sub")?.Value
                ?? throw new UnauthorizedAccessException(
                    "Invalid user.");
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var tenantId = GetTenantId();

                var result = await _service.GetAllAsync(
                    tenantId);

                return Ok(new
                {
                    success = true,
                    message = "GST transactions retrieved successfully.",
                    data = result
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // GET BY ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var tenantId = GetTenantId();

                var result = await _service.GetByIdAsync(
                    tenantId, id);

                if (result == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "GST transaction not found."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "GST transaction retrieved successfully.",
                    data = result
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] GSTTransactionCreateDto dto)
        {
            try
            {
                var tenantId = GetTenantId();
                var userId = GetUserId();

                var result = await _service.CreateAsync(
                    tenantId,
                    dto,
                    userId);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.GSTTransactionId },
                    new
                    {
                        success = true,
                        message = "GST transaction created successfully.",
                        data = result
                    });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (NotImplementedException)
            {
                return StatusCode(501, new
                {
                    success = false,
                    message = "GST master data integration is pending."
                });
            }
        }

        // UPDATE
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] GSTTransactionUpdateDto dto)
        {
            try
            {
                var tenantId = GetTenantId();
                var userId = GetUserId();

                var result = await _service.UpdateAsync(
                    tenantId,
                    id,
                    dto,
                    userId);

                if (result == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "GST transaction not found."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "GST transaction updated successfully.",
                    data = result
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (NotImplementedException)
            {
                return StatusCode(501, new
                {
                    success = false,
                    message = "GST master data integration is pending."
                });
            }
        }

        // SOFT DELETE
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var tenantId = GetTenantId();
                var userId = GetUserId();

                var result = await _service.DeleteAsync(
                    tenantId,
                    id,
                    userId);

                if (!result)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "GST transaction not found."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "GST transaction deleted successfully."
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }
}
