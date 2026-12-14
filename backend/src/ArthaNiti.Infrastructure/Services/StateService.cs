using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace ArthaNiti.Infrastructure.Services
{
    public class StateService : IStateService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<StateService> _logger;

        public StateService(
            ArthaNitiDbContext context,
            IHttpContextAccessor httpContextAccessor,
            ILogger<StateService> logger)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        // GET ALL STATES
        public async Task<List<StateResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.States
                .AsNoTracking()
                .Where(x => !x.IsDeleted)
                .OrderBy(x => x.StateName)
                .Select(x => new StateResponseDto
                {
                    StateId = x.StateId,
                    StateName = x.StateName,
                    Code = x.Code,
                    IsActive = x.IsActive,
                    IsDeleted = x.IsDeleted,
                    CreatedAt = x.CreatedAt,
                    CreatedBy = x.CreatedBy,
                    UpdatedAt = x.UpdatedAt,
                    UpdatedBy = x.UpdatedBy
                })
                .ToListAsync(cancellationToken);
        }

        // GET STATE BY ID
        public async Task<StateResponseDto?> GetByIdAsync(
            int stateId,
            CancellationToken cancellationToken = default)
        {
            return await _context.States
                .AsNoTracking()
                .Where(x => x.StateId == stateId && !x.IsDeleted)
                .Select(x => new StateResponseDto
                {
                    StateId = x.StateId,
                    StateName = x.StateName,
                    Code = x.Code,
                    IsActive = x.IsActive,
                    IsDeleted = x.IsDeleted,
                    CreatedAt = x.CreatedAt,
                    CreatedBy = x.CreatedBy,
                    UpdatedAt = x.UpdatedAt,
                    UpdatedBy = x.UpdatedBy
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        // CREATE STATE
        public async Task<int> CreateAsync(
            StateCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            var userId = GetCurrentUserId();

            var stateName = dto.StateName.Trim();
            var code = dto.Code.Trim().ToUpperInvariant();

            ValidateState(stateName, code);

            var nameExists = await _context.States.AnyAsync(
                x => x.StateName == stateName,
                cancellationToken);

            if (nameExists)
            {
                throw new ArgumentException(
                    "State name already exists.");
            }

            var codeExists = await _context.States.AnyAsync(
                x => x.Code == code,
                cancellationToken);

            if (codeExists)
            {
                throw new ArgumentException(
                    "State code already exists.");
            }

            var state = new State
            {
                StateName = stateName,
                Code = code,

                IsActive = dto.IsActive,
                IsDeleted = false,

                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId,

                UpdatedAt = null,
                UpdatedBy = null
            };

            await _context.States.AddAsync(
                state,
                cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "State {StateId} created by {UserId}",
                state.StateId,
                userId);

            return state.StateId;
        }

        // UPDATE STATE
        public async Task<bool> UpdateAsync(
            int stateId,
            StateUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            var userId = GetCurrentUserId();

            var state = await _context.States
                .FirstOrDefaultAsync(
                    x => x.StateId == stateId && !x.IsDeleted,
                    cancellationToken);

            if (state == null)
            {
                return false;
            }

            var stateName = dto.StateName.Trim();
            var code = dto.Code.Trim().ToUpperInvariant();

            ValidateState(stateName, code);

            var nameExists = await _context.States.AnyAsync(
                x => x.StateId != stateId &&
                     x.StateName == stateName,
                cancellationToken);

            if (nameExists)
            {
                throw new ArgumentException(
                    "State name already exists.");
            }

            var codeExists = await _context.States.AnyAsync(
                x => x.StateId != stateId &&
                     x.Code == code,
                cancellationToken);

            if (codeExists)
            {
                throw new ArgumentException(
                    "State code already exists.");
            }

            // Prevent deactivation when active cities exist
            if (!dto.IsActive)
            {
                var hasActiveCities = await _context.Cities.AnyAsync(
                    x => x.StateId == stateId &&
                         x.IsActive &&
                         !x.IsDeleted,
                    cancellationToken);

                if (hasActiveCities)
                {
                    throw new InvalidOperationException(
                        "Deactivate the associated cities before deactivating the state.");
                }
            }

            state.StateName = stateName;
            state.Code = code;
            state.IsActive = dto.IsActive;

            state.UpdatedAt = DateTime.UtcNow;
            state.UpdatedBy = userId;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "State {StateId} updated by {UserId}",
                stateId,
                userId);

            return true;
        }

        // SOFT DELETE STATE
        public async Task<bool> DeleteAsync(
            int stateId,
            CancellationToken cancellationToken = default)
        {
            var userId = GetCurrentUserId();

            var state = await _context.States
                .FirstOrDefaultAsync(
                    x => x.StateId == stateId && !x.IsDeleted,
                    cancellationToken);

            if (state == null)
            {
                return false;
            }

            var hasCities = await _context.Cities.AnyAsync(
                x => x.StateId == stateId && !x.IsDeleted,
                cancellationToken);

            if (hasCities)
            {
                throw new InvalidOperationException(
                    "Cannot delete state because associated cities exist.");
            }

            state.IsDeleted = true;
            state.IsActive = false;

            state.UpdatedAt = DateTime.UtcNow;
            state.UpdatedBy = userId;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "State {StateId} deleted by {UserId}",
                stateId,
                userId);

            return true;
        }

        // GET ACTIVE STATES FOR DROPDOWN
        public async Task<List<StateResponseDto>> GetActiveAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.States
                .AsNoTracking()
                .Where(x => x.IsActive && !x.IsDeleted)
                .OrderBy(x => x.StateName)
                .Select(x => new StateResponseDto
                {
                    StateId = x.StateId,
                    StateName = x.StateName,
                    Code = x.Code,
                    IsActive = x.IsActive,
                    IsDeleted = x.IsDeleted,
                    CreatedAt = x.CreatedAt,
                    CreatedBy = x.CreatedBy,
                    UpdatedAt = x.UpdatedAt,
                    UpdatedBy = x.UpdatedBy
                })
                .ToListAsync(cancellationToken);
        }

        // VALIDATE STATE FIELDS
        private static void ValidateState(
            string stateName,
            string code)
        {
            if (string.IsNullOrWhiteSpace(stateName))
            {
                throw new ArgumentException(
                    "State name is required.");
            }

            if (stateName.Length > 150)
            {
                throw new ArgumentException(
                    "State name cannot exceed 150 characters.");
            }

            if (string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentException(
                    "State code is required.");
            }

            if (code.Length > 50)
            {
                throw new ArgumentException(
                    "State code cannot exceed 50 characters.");
            }
        }

        // GET CURRENT USER ID FROM JWT
        private string GetCurrentUserId()
        {
            var user = _httpContextAccessor.HttpContext?.User;

            var userId =
                user?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? user?.FindFirst("sub")?.Value;

            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new UnauthorizedAccessException(
                    "A valid user ID is required.");
            }

            return userId;
        }
    }
}
