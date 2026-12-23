using ArthaNiti.Application.DTOs.GSTReturnSections;
using ArthaNiti.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArthaNiti.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GSTReturnSectionsController : ControllerBase
    {
        private readonly IGSTReturnSectionService _service;

        public GSTReturnSectionsController(
            IGSTReturnSectionService service)
        {
            _service = service;
        }

        // GET: api/GSTReturnSections
        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.GetAllAsync(cancellationToken);

                return Ok(new
                {
                    success = true,
                    message = "GST return sections retrieved successfully.",
                    data = result,
                    errors = (object?)null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error retrieving GST return sections.",
                    data = (object?)null,
                    errors = ex.Message
                });
            }
        }

        // GET: api/GSTReturnSections/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _service.GetByIdAsync(id);

                if (result == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "GST return section not found.",
                        data = (object?)null,
                        errors = (object?)null
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "GST return section retrieved successfully.",
                    data = result,
                    errors = (object?)null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error retrieving GST return section.",
                    data = (object?)null,
                    errors = ex.Message
                });
            }
        }

        // POST: api/GSTReturnSections
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] GSTReturnSectionCreateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid GST return section details.",
                        data = (object?)null,
                        errors = ModelState
                    });
                }

                var result = await _service.CreateAsync(dto);

                return Ok(new
                {
                    success = true,
                    message = "GST return section created successfully.",
                    data = result,
                    errors = (object?)null
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message,
                    data = (object?)null,
                    errors = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error creating GST return section.",
                    data = (object?)null,
                    errors = ex.Message
                });
            }
        }

        // PUT: api/GSTReturnSections/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] GSTReturnSectionUpdateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid GST return section details.",
                        data = (object?)null,
                        errors = ModelState
                    });
                }

                var result = await _service.UpdateAsync(id, dto);

                if (result == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "GST return section not found.",
                        data = (object?)null,
                        errors = (object?)null
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "GST return section updated successfully.",
                    data = result,
                    errors = (object?)null
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message,
                    data = (object?)null,
                    errors = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error updating GST return section.",
                    data = (object?)null,
                    errors = ex.Message
                });
            }
        }

        // DELETE: api/GSTReturnSections/1
        // Performs soft delete.
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _service.DeleteAsync(id);

                if (!result)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "GST return section not found.",
                        data = false,
                        errors = (object?)null
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "GST return section deleted successfully.",
                    data = true,
                    errors = (object?)null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error deleting GST return section.",
                    data = false,
                    errors = ex.Message
                });
            }
        }
    }
}