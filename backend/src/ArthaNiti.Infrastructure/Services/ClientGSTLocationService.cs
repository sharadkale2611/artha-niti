
using ArthaNiti.Application.DTOs.ClientGSTLocations;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace ArthaNiti.Infrastructure.Services
{
    public class ClientGSTLocationService : IClientGSTLocationService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly ILogger<ClientGSTLocationService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ClientGSTLocationService(
            ArthaNitiDbContext context,
            ILogger<ClientGSTLocationService> logger,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        // GET ALL
        public async Task<List<ClientGSTLocationResponseDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.ClientGSTLocations
                .AsNoTracking()
                .Where(x => !x.IsDeleted)
                .OrderByDescending(x => x.GSTLocationId)
                .Select(x => new ClientGSTLocationResponseDto
                {
                    GSTLocationId = x.GSTLocationId,
                    TenantId = x.TenantId,
                    ClientId = x.ClientId,
                    GSTRegistrationId = x.GSTRegistrationId,

                    LocationName = x.LocationName,
                    LocationCode = x.LocationCode,

                    AddressLine1 = x.AddressLine1,
                    AddressLine2 = x.AddressLine2,

                    CityId = x.CityId,
                    CityName = _context.Cities
                        .Where(c => c.CityId == x.CityId)
                        .Select(c => c.CityName)
                        .FirstOrDefault(),

                    StateId = x.StateId,
                    StateName = _context.States
                        .Where(s => s.StateId == x.StateId)
                        .Select(s => s.StateName)
                        .FirstOrDefault(),

                    Pincode = x.Pincode,
                    IsPrimary = x.IsPrimary,
                    IsActive = x.IsActive,

                    CreatedAt = x.CreatedAt,
                    CreatedBy = x.CreatedBy,
                    UpdatedAt = x.UpdatedAt,
                    UpdatedBy = x.UpdatedBy
                })
                .ToListAsync(cancellationToken);
        }

        // GET BY ID
        public async Task<ClientGSTLocationResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            return await _context.ClientGSTLocations
                .AsNoTracking()
                .Where(x =>
                    x.GSTLocationId == id &&
                    !x.IsDeleted)
                .Select(x => new ClientGSTLocationResponseDto
                {
                    GSTLocationId = x.GSTLocationId,
                    TenantId = x.TenantId,
                    ClientId = x.ClientId,
                    GSTRegistrationId = x.GSTRegistrationId,

                    LocationName = x.LocationName,
                    LocationCode = x.LocationCode,

                    AddressLine1 = x.AddressLine1,
                    AddressLine2 = x.AddressLine2,

                    CityId = x.CityId,
                    CityName = _context.Cities
                        .Where(c => c.CityId == x.CityId)
                        .Select(c => c.CityName)
                        .FirstOrDefault(),

                    StateId = x.StateId,
                    StateName = _context.States
                        .Where(s => s.StateId == x.StateId)
                        .Select(s => s.StateName)
                        .FirstOrDefault(),

                    Pincode = x.Pincode,
                    IsPrimary = x.IsPrimary,
                    IsActive = x.IsActive,

                    CreatedAt = x.CreatedAt,
                    CreatedBy = x.CreatedBy,
                    UpdatedAt = x.UpdatedAt,
                    UpdatedBy = x.UpdatedBy
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        // GET BY GST REGISTRATION ID
        public async Task<List<ClientGSTLocationResponseDto>>
            GetByRegistrationIdAsync(
                int registrationId,
                CancellationToken cancellationToken = default)
        {
            return await _context.ClientGSTLocations
                .AsNoTracking()
                .Where(x =>
                    x.GSTRegistrationId == registrationId &&
                    !x.IsDeleted)
                .OrderByDescending(x => x.IsPrimary)
                .ThenBy(x => x.LocationName)
                .Select(x => new ClientGSTLocationResponseDto
                {
                    GSTLocationId = x.GSTLocationId,
                    TenantId = x.TenantId,
                    ClientId = x.ClientId,
                    GSTRegistrationId = x.GSTRegistrationId,

                    LocationName = x.LocationName,
                    LocationCode = x.LocationCode,

                    AddressLine1 = x.AddressLine1,
                    AddressLine2 = x.AddressLine2,

                    CityId = x.CityId,
                    CityName = _context.Cities
                        .Where(c => c.CityId == x.CityId)
                        .Select(c => c.CityName)
                        .FirstOrDefault(),

                    StateId = x.StateId,
                    StateName = _context.States
                        .Where(s => s.StateId == x.StateId)
                        .Select(s => s.StateName)
                        .FirstOrDefault(),

                    Pincode = x.Pincode,
                    IsPrimary = x.IsPrimary,
                    IsActive = x.IsActive,

                    CreatedAt = x.CreatedAt,
                    CreatedBy = x.CreatedBy,
                    UpdatedAt = x.UpdatedAt,
                    UpdatedBy = x.UpdatedBy
                })
                .ToListAsync(cancellationToken);
        }

        // CREATE
        public async Task<ClientGSTLocationResponseDto> CreateAsync(
            ClientGSTLocationCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            ValidateLocation(
                dto.LocationName,
                dto.AddressLine1,
                dto.Pincode);

            // Temporary TenantId
            // Replace with authenticated user's TenantId.
            int tenantId = GetCurrentTenantId();

            // Validate Client and GST Registration
            await ValidateRegistrationAsync(
                dto.ClientId,
                dto.GSTRegistrationId,
                tenantId,
                cancellationToken);

            // Unset existing primary location
            if (dto.IsPrimary)
            {
                await UnsetExistingPrimaryAsync(
                    dto.ClientId,
                    dto.GSTRegistrationId,
                    tenantId,
                    cancellationToken);
            }

            var entity = new ClientGSTLocation
            {
                TenantId = tenantId,
                ClientId = dto.ClientId,

                GSTRegistrationId = dto.GSTRegistrationId,

                LocationName = dto.LocationName.Trim(),
                LocationCode = dto.LocationCode?.Trim(),

                AddressLine1 = dto.AddressLine1.Trim(),
                AddressLine2 = dto.AddressLine2?.Trim(),

                CityId = dto.CityId,
                StateId = dto.StateId,

                Pincode = dto.Pincode.Trim(),

                IsPrimary = dto.IsPrimary,
                IsActive = dto.IsActive,
                IsDeleted = false,

                CreatedAt = DateTime.Now,
                CreatedBy = GetCurrentUserId(),

                UpdatedAt = null,
                UpdatedBy = null
            };

            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        cancellationToken);

                _context.ClientGSTLocations.Add(entity);

                await _context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex,
                    "Client GST Location insert failed.");

                throw new InvalidOperationException(
                    $"Failed to save GST Location: {ex.InnerException?.Message ?? ex.Message}",
                    ex);
            }

            var response = await GetByIdAsync(
                entity.GSTLocationId,
                cancellationToken);

            return response ?? throw new InvalidOperationException(
                "GST Location created but could not be retrieved.");
        }

        // UPDATE
        public async Task<ClientGSTLocationResponseDto?> UpdateAsync(
            int id,
            ClientGSTLocationUpdateDto dto,
            CancellationToken cancellationToken = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            ValidateLocation(
                dto.LocationName,
                dto.AddressLine1,
                dto.Pincode);

            int tenantId = GetCurrentTenantId();
            // Temporary TenantId.

            var entity = await _context.ClientGSTLocations
                .FirstOrDefaultAsync(
                    x => x.GSTLocationId == id &&
                         x.TenantId == tenantId &&
                         !x.IsDeleted,
                    cancellationToken);

            if (entity == null)
                return null;

            // Validate Client and GST Registration
            await ValidateRegistrationAsync(
                dto.ClientId,
                dto.GSTRegistrationId,
                tenantId,
                cancellationToken);

            if (dto.IsPrimary)
            {
                await UnsetExistingPrimaryAsync(
                    dto.ClientId,
                    dto.GSTRegistrationId,
                    tenantId,
                    cancellationToken,
                    id);
            }

            entity.ClientId = dto.ClientId;
            entity.GSTRegistrationId = dto.GSTRegistrationId;

            entity.LocationName = dto.LocationName.Trim();
            entity.LocationCode = dto.LocationCode?.Trim();

            entity.AddressLine1 = dto.AddressLine1.Trim();
            entity.AddressLine2 = dto.AddressLine2?.Trim();

            entity.CityId = dto.CityId;
            entity.StateId = dto.StateId;

            entity.Pincode = dto.Pincode.Trim();

            entity.IsPrimary = dto.IsPrimary;
            entity.IsActive = dto.IsActive;

            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = GetCurrentUserId();

            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        cancellationToken);

                await _context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex,
                    "Client GST Location update failed.");

                throw new InvalidOperationException(
                    $"Failed to update GST Location: {ex.InnerException?.Message ?? ex.Message}",
                    ex);
            }

            return await GetByIdAsync(id, cancellationToken);
        }

        // SOFT DELETE
        public async Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            int tenantId = GetCurrentTenantId();
            // Temporary TenantId.

            var entity = await _context.ClientGSTLocations
                .FirstOrDefaultAsync(
                    x => x.GSTLocationId == id &&
                         x.TenantId == tenantId &&
                         !x.IsDeleted,
                    cancellationToken);

            if (entity == null)
                return false;

            entity.IsDeleted = true;
            entity.IsActive = false;
            entity.IsPrimary = false;

            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedBy = GetCurrentUserId();

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }

        // VALIDATE CLIENT AND GST REGISTRATION
        private async Task ValidateRegistrationAsync(
            int clientId,
            int? registrationId,
            int tenantId,
            CancellationToken cancellationToken)
        {
            // Validate Client
            bool clientExists = await _context.Clients.AnyAsync(
                x => x.Id == clientId &&
                     x.TenantId == tenantId &&
                     !x.IsDeleted,
                cancellationToken);

            if (!clientExists)
            {
                throw new InvalidOperationException(
                    "Client not found for this tenant.");
            }

            // GST Registration is optional
            if (!registrationId.HasValue)
                return;

            // Validate GST Registration belongs to selected Client
            bool registrationExists =
                await _context.ClientGSTRegistrations.AnyAsync(
                    x => x.GSTRegistrationId == registrationId.Value &&
                         x.ClientId == clientId &&
                         x.TenantId == tenantId &&
                         !x.IsDeleted,
                    cancellationToken);

            if (!registrationExists)
            {
                throw new InvalidOperationException(
                    "GST Registration not found for this client.");
            }
        }

        // VALIDATE LOCATION DETAILS
        private static void ValidateLocation(
            string locationName,
            string addressLine1,
            string pincode)
        {
            if (string.IsNullOrWhiteSpace(locationName))
                throw new ArgumentException(
                    "Location name is required.");

            if (string.IsNullOrWhiteSpace(addressLine1))
                throw new ArgumentException(
                    "Address Line 1 is required.");

            if (string.IsNullOrWhiteSpace(pincode) ||
                !Regex.IsMatch(pincode, @"^[0-9]{6}$"))
            {
                throw new ArgumentException(
                    "Pincode must contain exactly 6 digits.");
            }
        }

        // UNSET EXISTING PRIMARY LOCATION
        private async Task UnsetExistingPrimaryAsync(
            int clientId,
            int? registrationId,
            int tenantId,
            CancellationToken cancellationToken,
            int? excludeLocationId = null)
        {
            var existingLocations =
                await _context.ClientGSTLocations
                    .Where(x =>
                        x.ClientId == clientId &&
                        x.GSTRegistrationId == registrationId &&
                        x.TenantId == tenantId &&
                        x.IsPrimary &&
                        !x.IsDeleted &&
                        (!excludeLocationId.HasValue ||
                         x.GSTLocationId != excludeLocationId.Value))
                    .ToListAsync(cancellationToken);

            foreach (var location in existingLocations)
            {
                location.IsPrimary = false;
                location.UpdatedAt = DateTime.Now;
                location.UpdatedBy = GetCurrentUserId();
            }
        }

        private int GetCurrentTenantId()
        {
            var tenantIdClaim = _httpContextAccessor.HttpContext?
                .User?
                .FindFirst("TenantId")?.Value;

            if (string.IsNullOrWhiteSpace(tenantIdClaim) ||
                !int.TryParse(tenantIdClaim, out int tenantId))
            {
                throw new UnauthorizedAccessException(
                    "TenantId not found in logged-in user claims.");
            }

            return tenantId;
        }

        // GET CURRENT USER ID
        private string? GetCurrentUserId()
        {
            return _httpContextAccessor.HttpContext?
                .User?
                .FindFirst(ClaimTypes.NameIdentifier)?
                .Value;
        }
    }
}
