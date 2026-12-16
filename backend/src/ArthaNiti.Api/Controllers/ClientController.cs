
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.DTOs.Client;
using ArthaNiti.Application.Interfaces;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

using System.Security.Claims;

namespace ArthaNiti.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    [ExcludeSuperAdmin]
    public class ClientController : ControllerBase
    {
        private readonly IClientService _clientService;

        public ClientController(IClientService clientService)
        {
            _clientService = clientService;
        }

        // ==========================================
        // GET TENANT ID
        // ==========================================

        private long GetTenantId()
        {
            var claim = User.FindFirst("TenantId")
                ?? User.FindFirst("tenantId")
                ?? User.FindFirst("tenant_id");

            if (claim == null ||
                !long.TryParse(claim.Value, out long tenantId))
            {
                throw new UnauthorizedAccessException(
                    "Tenant information not found.");
            }

            return tenantId;
        }

        // ==========================================
        // GET LOGGED IN USER ID
        // ==========================================

        private string GetUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)
                ?? User.FindFirst("sub");

            if (claim == null || string.IsNullOrWhiteSpace(claim.Value))
            {
                throw new UnauthorizedAccessException(
                    "User information not found.");
            }

            return claim.Value;
        }

        // ==========================================
        // 1. GET ALL CLIENTS
        // GET: api/Client
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? search,
            [FromQuery] long? stageId,
            [FromQuery] long? assignedTo,
            [FromQuery] int? month,
            [FromQuery] int? year,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate)
        {
            if (month.HasValue && (month < 1 || month > 12))
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid month.",
                    Errors = ["Month must be between 1 and 12."]
                });
            }

            if (fromDate.HasValue &&
                toDate.HasValue &&
                fromDate.Value.Date > toDate.Value.Date)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid date range.",
                    Errors = ["From date cannot be greater than to date."]
                });
            }

            var data = await _clientService.GetAllAsync(
                GetTenantId(),
                search,
                stageId,
                assignedTo,
                month,
                year,
                fromDate,
                toDate
            );

            return Ok(new ApiResponse<List<ResponseClientDto>>
            {
                Success = true,
                Message = "Clients fetched successfully.",
                Data = data
            });
        }

        [HttpGet("stages")]
        public async Task<IActionResult> GetStages()
        {
            var data = await _clientService.GetStagesAsync(GetTenantId());
            return Ok(new ApiResponse<List<ClientStageDto>>
            {
                Success = true,
                Message = "Onboarding stages fetched successfully.",
                Data = data
            });
        }

        [HttpGet("groups")]
        public async Task<IActionResult> GetGroups()
        {
            var data = await _clientService.GetGroupsAsync(GetTenantId());
            return Ok(new ApiResponse<List<ClientGroupDto>>
            {
                Success = true,
                Message = "Client groups fetched successfully.",
                Data = data
            });
        }

        [HttpGet("assigned-users")]
        public async Task<IActionResult> GetAssignedUsers()
        {
            var data = await _clientService.GetAssignedUsersAsync(GetTenantId());
            return Ok(new ApiResponse<List<ClientAssignedUserDto>>
            {
                Success = true,
                Message = "Assigned users fetched successfully.",
                Data = data
            });
        }

        // ==========================================
        // 2. GET MY CLIENTS
        // GET: api/Client/my-clients
        // ==========================================

        [HttpGet("my-clients")]
        public async Task<IActionResult> GetMyClients()
        {
            var data = await _clientService.GetMyClientsAsync(
                GetTenantId(),
                GetUserId()
            );

            return Ok(new ApiResponse<List<ResponseClientDto>>
            {
                Success = true,
                Message = "My clients fetched successfully.",
                Data = data
            });
        }

        // ==========================================
        // 3. GET AWAITING SIGN OFF CLIENTS
        // GET: api/Client/awaiting-sign-off
        // ==========================================

        [HttpGet("awaiting-sign-off")]
        public async Task<IActionResult> GetAwaitingSignOff()
        {
            var data = await _clientService.GetAwaitingSignOffAsync(
                GetTenantId()
            );

            return Ok(new ApiResponse<List<ResponseClientDto>>
            {
                Success = true,
                Message = "Awaiting sign-off clients fetched successfully.",
                Data = data
            });
        }

        // ==========================================
        // 4. GET CLIENT BY ID
        // GET: api/Client/1
        // ==========================================

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id)
        {
            var data = await _clientService.GetByIdAsync(
                id,
                GetTenantId()
            );

            if (data == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Client not found."
                });
            }

            return Ok(new ApiResponse<ResponseClientDto>
            {
                Success = true,
                Message = "Client fetched successfully.",
                Data = data
            });
        }

        // ==========================================
        // 5. CREATE CLIENT
        // POST: api/Client
        // ==========================================

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] ClientCreateDto dto)
        {
            try
            {
                var data = await _clientService.CreateAsync(
                    dto,
                    GetTenantId(),
                    GetUserId()
                );

                return StatusCode(201,
                    new ApiResponse<ResponseClientDto>
                    {
                        Success = true,
                        Message = "Client created successfully.",
                        Data = data
                    });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }

        }

        // ==========================================
        // 6. UPDATE CLIENT
        // PUT: api/Client/1
        // ==========================================

        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(
            long id,
            [FromBody] ClientUpdateDto dto)
        {
            try
            {
                var data = await _clientService.UpdateAsync(
                    id,
                    dto,
                    GetTenantId(),
                    GetUserId()
                );

                if (data == null)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Client not found."
                    });
                }

                return Ok(new ApiResponse<ResponseClientDto>
                {
                    Success = true,
                    Message = "Client updated successfully.",
                    Data = data
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }

        }

        // ==========================================
        // 7. DELETE CLIENT (SOFT DELETE)
        // DELETE: api/Client/1
        // ==========================================

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id)
        {
            // TODO: Verify client.delete permission.

            var deleted = await _clientService.DeleteAsync(
                id,
                GetTenantId(),
                GetUserId()
            );

            if (!deleted)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Client not found."
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Client deleted successfully."
            });
        }

        [HttpGet("{id:long}/workflow")]
        public async Task<IActionResult> GetWorkflow(long id)
        {
            var data = await _clientService.GetWorkflowAsync(id, GetTenantId());
            if (data == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Client onboarding workflow not found."
                });
            }

            return Ok(new ApiResponse<ClientWorkflowDto>
            {
                Success = true,
                Message = "Client onboarding workflow fetched successfully.",
                Data = data
            });
        }

        [HttpPut("{id:long}/workflow/verify")]
        public Task<IActionResult> Verify(long id, [FromBody] ClientWorkflowDecisionDto dto) =>
            ApplyWorkflowDecision(
                () => _clientService.VerifyAsync(id, GetTenantId(), dto.Note, GetUserId()),
                "Client verification completed successfully.");

        [HttpPut("{id:long}/workflow/approve")]
        public Task<IActionResult> Approve(long id, [FromBody] ClientWorkflowDecisionDto dto) =>
            ApplyWorkflowDecision(
                () => _clientService.ApproveAsync(id, GetTenantId(), dto.Note, GetUserId()),
                "Client approval completed; awaiting sign-off.");

        [HttpPut("{id:long}/workflow/reject")]
        public Task<IActionResult> Reject(long id, [FromBody] ClientWorkflowDecisionDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.StepCode) ||
                string.IsNullOrWhiteSpace(dto.Note))
            {
                return Task.FromResult<IActionResult>(BadRequest(
                    new ApiResponse<object>
                    {
                        Success = false,
                        Message = "A workflow step and rejection reason are required."
                    }));
            }

            return ApplyWorkflowDecision(
                () => _clientService.RejectAsync(
                    id, GetTenantId(), dto.StepCode, dto.Note, GetUserId()),
                "Client onboarding rejected.");
        }

        [HttpPut("{id:long}/workflow/reopen")]
        public Task<IActionResult> Reopen(long id, [FromBody] ClientWorkflowDecisionDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.StepCode))
            {
                return Task.FromResult<IActionResult>(BadRequest(
                    new ApiResponse<object>
                    {
                        Success = false,
                        Message = "A workflow step is required."
                    }));
            }

            return ApplyWorkflowDecision(
                () => _clientService.ReopenAsync(
                    id, GetTenantId(), dto.StepCode, GetUserId()),
                "Rejected onboarding step reopened.");
        }

        private async Task<IActionResult> ApplyWorkflowDecision(
            Func<Task<ClientWorkflowDto?>> action,
            string successMessage)
        {
            try
            {
                var data = await action();
                if (data == null)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Client onboarding workflow not found."
                    });
                }

                return Ok(new ApiResponse<ClientWorkflowDto>
                {
                    Success = true,
                    Message = successMessage,
                    Data = data
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        // ==========================================
        // 9. SIGN OFF CLIENT
        // PUT: api/Client/1/sign-off
        // ==========================================

        [HttpPut("{id:long}/sign-off")]
        public async Task<IActionResult> SignOff(long id)
        {
            var result = await _clientService.SignOffAsync(
                id,
                GetTenantId(),
                GetUserId()
            );

            if (!result)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Client cannot be signed off."
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Client signed off successfully."
            });
        }
    }

    [AttributeUsage(AttributeTargets.Class)]
    internal sealed class ExcludeSuperAdminAttribute : Attribute, IAsyncAuthorizationFilter
    {
        public Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            if (context.HttpContext.User.IsInRole("SuperAdmin"))
            {
                context.Result = new ForbidResult();
            }

            return Task.CompletedTask;
        }
    }
}
