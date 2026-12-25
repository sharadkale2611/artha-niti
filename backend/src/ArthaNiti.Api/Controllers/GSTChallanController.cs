using ArthaNiti.Application.DTOs.GSTChallan;
using ArthaNiti.Application.Interfaces;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using System;
using System.Threading;
using System.Threading.Tasks;

namespace ArthaNiti.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GSTChallansController : ControllerBase
    {
        private readonly IGSTChallanService _gstChallanService;
        private readonly ILogger _logger;
        public GSTChallansController(
            IGSTChallanService gstChallanService, ILogger<GSTChallansController> logger)
        {
            _gstChallanService = gstChallanService;
            _logger = logger;
        }

        // GET: api/GSTChallans
        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _gstChallanService.GetAllAsync(
                    cancellationToken);

                return Ok(new
                {
                    success = true,
                    message = "GST Challans retrieved successfully.",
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
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error retrieving GST Challans.",
                    errors = ex.Message
                });
            }
        }

        // GET: api/GSTChallans/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(
            int id,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _gstChallanService.GetByIdAsync(
                    id,
                    cancellationToken);

                if (result == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "GST Challan not found."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "GST Challan retrieved successfully.",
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
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error retrieving GST Challan.",
                    errors = ex.Message
                });
            }
        }

        // POST: api/GSTChallans
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create(
            [FromForm] GSTChallanCreateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _gstChallanService.CreateAsync(
                    dto,
                    cancellationToken);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.GSTChallanId },
                    new
                    {
                        success = true,
                        message = "GST Challan created successfully.",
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
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            //catch (Exception ex)
            //{
            //    return StatusCode(500, new
            //    {
            //        success = false,
            //        message = "Error creating GST Challan.",
            //        errors = ex.Message
            //    });
            //}
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "GST Challan Create Failed. Inner Exception: {InnerException}",
                    ex.InnerException?.Message
                );

                return StatusCode(500, new
                {
                    success = false,
                    message = "GST Challan creation failed.",
                    errors = new[]
                    {
            ex.Message,
            ex.InnerException?.Message
        }
                });
            }
        }

        // PUT: api/GSTChallans/1
        [HttpPut("{id:int}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(
            int id,
            [FromForm] GSTChallanUpdateDto dto,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _gstChallanService.UpdateAsync(
                    id,
                    dto,
                    cancellationToken);

                if (result == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "GST Challan not found."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "GST Challan updated successfully.",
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
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error updating GST Challan.",
                    errors = ex.Message
                });
            }
        }

        // DELETE: api/GSTChallans/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id,
            CancellationToken cancellationToken)
        {
            try
            {
                bool deleted = await _gstChallanService.DeleteAsync(
                    id,
                    cancellationToken);

                if (!deleted)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "GST Challan not found."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "GST Challan deleted successfully."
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
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error deleting GST Challan.",
                    errors = ex.Message
                });
            }
        }
    }
}