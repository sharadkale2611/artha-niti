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
    public class CityService : ICityService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<CityService> _logger;

        public CityService(
            ArthaNitiDbContext context,
            IHttpContextAccessor httpContextAccessor,
            ILogger<CityService> logger)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        // GET ALL CITIES
        public async Task<List<CityResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            return await GetCityQuery()
                .OrderBy(x => x.StateName)
                .ThenBy(x => x.CityName)
                .ToListAsync(cancellationToken);
        }

        // GET CITY BY ID
        public async Task<CityResponseDto?> GetByIdAsync(
            int cityId,
            CancellationToken cancellationToken = default)
        {
            return await GetCityQuery()
                .FirstOrDefaultAsync(
                    x => x.CityId == cityId,
                    cancellationToken);
        }

        // CREATE CITY
        public async Task<int> CreateAsync(
            CityCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            var userId = GetCurrentUserId();

            var cityName = dto.CityName.Trim();

            ValidateCityName(cityName);

            await ValidateStateAsync(
                dto.StateId,
                cancellationToken);

            var cityExists = await _context.Cities.AnyAsync(
                x => x.StateId == dto.StateId &&
                     x.CityName == cityName,
                cancellationToken);

            if (cityExists)
            {
                throw new ArgumentException(
                    "City already exists in the selected state.");
            }

            var city = new City
            {
                StateId = dto.StateId,
                CityName = cityName,

                IsActive = dto.IsActive,
                IsDeleted = false,

                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId,

                UpdatedAt = null,
                UpdatedBy = null
            };

            await _context.Cities.AddAsync(
                city,
                cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "City {CityId} created for State {StateId} by {UserId}",
                city.CityId,
                city.StateId,
                userId);

            return city.CityId;
        }

        // UPDATE CITY
        public async Task<bool> UpdateAsync(
            int cityId,
            CityUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            var userId = GetCurrentUserId();

            var city = await _context.Cities
                .FirstOrDefaultAsync(
                    x => x.CityId == cityId && !x.IsDeleted,
                    cancellationToken);

            if (city == null)
            {
                return false;
            }

            var cityName = dto.CityName.Trim();

            ValidateCityName(cityName);

            await ValidateStateAsync(
                dto.StateId,
                cancellationToken);

            var cityExists = await _context.Cities.AnyAsync(
                x => x.CityId != cityId &&
                     x.StateId == dto.StateId &&
                     x.CityName == cityName,
                cancellationToken);

            if (cityExists)
            {
                throw new ArgumentException(
                    "City already exists in the selected state.");
            }

            city.StateId = dto.StateId;
            city.CityName = cityName;
            city.IsActive = dto.IsActive;

            city.UpdatedAt = DateTime.UtcNow;
            city.UpdatedBy = userId;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "City {CityId} updated by {UserId}",
                cityId,
                userId);

            return true;
        }

        // SOFT DELETE CITY
        public async Task<bool> DeleteAsync(
            int cityId,
            CancellationToken cancellationToken = default)
        {
            var userId = GetCurrentUserId();

            var city = await _context.Cities
                .FirstOrDefaultAsync(
                    x => x.CityId == cityId && !x.IsDeleted,
                    cancellationToken);

            if (city == null)
            {
                return false;
            }

            city.IsActive = false;
            city.IsDeleted = true;

            city.UpdatedAt = DateTime.UtcNow;
            city.UpdatedBy = userId;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "City {CityId} deleted by {UserId}",
                cityId,
                userId);

            return true;
        }

        // GET ACTIVE CITIES BY STATE ID
        public async Task<List<CityResponseDto>> GetByStateIdAsync(
            int stateId,
            CancellationToken cancellationToken = default)
        {
            await ValidateStateAsync(
                stateId,
                cancellationToken);

            return await GetCityQuery()
                .Where(x => x.StateId == stateId && x.IsActive)
                .OrderBy(x => x.CityName)
                .ToListAsync(cancellationToken);
        }

        // COMMON CITY RESPONSE QUERY
        private IQueryable<CityResponseDto> GetCityQuery()
        {
            return
                from city in _context.Cities.AsNoTracking()

                join state in _context.States.AsNoTracking()
                    on city.StateId equals state.StateId

                where !city.IsDeleted && !state.IsDeleted

                select new CityResponseDto
                {
                    CityId = city.CityId,
                    StateId = city.StateId,
                    StateName = state.StateName,
                    CityName = city.CityName,

                    IsActive = city.IsActive,
                    IsDeleted = city.IsDeleted,

                    CreatedAt = city.CreatedAt,
                    CreatedBy = city.CreatedBy,

                    UpdatedAt = city.UpdatedAt,
                    UpdatedBy = city.UpdatedBy
                };
        }

        // VALIDATE STATE ID
        private async Task ValidateStateAsync(
            int stateId,
            CancellationToken cancellationToken)
        {
            if (stateId <= 0)
            {
                throw new ArgumentException(
                    "A valid StateId is required.");
            }

            var stateExists = await _context.States.AnyAsync(
                x => x.StateId == stateId &&
                     x.IsActive &&
                     !x.IsDeleted,
                cancellationToken);

            if (!stateExists)
            {
                throw new ArgumentException(
                    "Selected state does not exist or is inactive.");
            }
        }

        // VALIDATE CITY NAME
        private static void ValidateCityName(string cityName)
        {
            if (string.IsNullOrWhiteSpace(cityName))
            {
                throw new ArgumentException(
                    "City name is required.");
            }

            if (cityName.Length > 150)
            {
                throw new ArgumentException(
                    "City name cannot exceed 150 characters.");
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
