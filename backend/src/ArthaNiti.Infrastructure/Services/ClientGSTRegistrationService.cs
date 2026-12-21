using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ArthaNiti.Infrastructure.Services
{
    public class ClientGSTRegistrationService : IClientGSTRegistrationService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly ILogger<ClientGSTRegistrationService> _logger;

        public ClientGSTRegistrationService(
            ArthaNitiDbContext context,
            ILogger<ClientGSTRegistrationService> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET ALL GST REGISTRATIONS
        public async Task<IEnumerable<ClientGSTRegistrationResponseDto>>
            GetAllAsync(int tenantId)
        {
            return await _context.ClientGSTRegistrations
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => MapToResponse(x))
                .ToListAsync();
        }

        // GET GST REGISTRATION BY ID
        public async Task<ClientGSTRegistrationResponseDto?> GetByIdAsync(
            int id,
            int tenantId)
        {
            var registration = await _context.ClientGSTRegistrations
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.GSTRegistrationId == id &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted);

            return registration == null
                ? null
                : MapToResponse(registration);
        }

        // CREATE GST REGISTRATION
        public async Task<ClientGSTRegistrationResponseDto> CreateAsync(
            ClientGSTRegistrationCreateDto dto,
            int tenantId,
            string? userId)
        {
            if (dto == null)
                throw new ArgumentException("Invalid request.");

            var gstin = dto.GSTIN?.Trim().ToUpperInvariant()
                ?? string.Empty;

            var legalName = dto.LegalName?.Trim()
                ?? string.Empty;

            var registrationType = dto.RegistrationType?.Trim()
                ?? string.Empty;

            var status = string.IsNullOrWhiteSpace(dto.Status)
                ? "Active"
                : dto.Status.Trim();

            if (string.IsNullOrWhiteSpace(gstin))
                throw new ArgumentException("GSTIN is required.");

            if (gstin.Length != 15)
                throw new ArgumentException(
                    "GSTIN must contain exactly 15 characters.");

            if (string.IsNullOrWhiteSpace(legalName))
                throw new ArgumentException("Legal name is required.");

            if (string.IsNullOrWhiteSpace(registrationType))
                throw new ArgumentException(
                    "Registration type is required.");

            var gstinExists = await _context.ClientGSTRegistrations
                .AnyAsync(x =>
                    x.TenantId == tenantId &&
                    x.GSTIN == gstin);

            if (gstinExists)
                throw new InvalidOperationException(
                    "This GSTIN is already registered for this tenant.");

            var clientExists = await _context.Clients
                .AnyAsync(x =>
                    x.Id == dto.ClientId &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted);

            if (!clientExists)
                throw new ArgumentException(
                    "Select a valid active client.");

            var stateExists = await _context.States
                .AnyAsync(x =>
                    x.StateId == dto.StateId &&
                    x.IsActive &&
                    !x.IsDeleted);

            if (!stateExists)
                throw new ArgumentException(
                    "Select a valid active state.");

            var registration = new ClientGSTRegistration
            {
                TenantId = tenantId,
                ClientId = dto.ClientId,

                GSTIN = gstin,
                LegalName = legalName,

                TradeName = string.IsNullOrWhiteSpace(dto.TradeName)
                    ? null
                    : dto.TradeName.Trim(),

                RegistrationType = registrationType,
                RegistrationDate = dto.RegistrationDate,
                StateId = dto.StateId,

                IsComposition = dto.IsComposition,
                IsReverseChargeApplicable =
                    dto.IsReverseChargeApplicable,

                FilingFrequency =
                    string.IsNullOrWhiteSpace(dto.FilingFrequency)
                        ? null
                        : dto.FilingFrequency.Trim(),

                IsPrimary = dto.IsPrimary,
                Status = status,

                IsActive = true,
                IsDeleted = false,

                CreatedAt = DateTime.Now,
                CreatedBy = userId
            };

            await _context.ClientGSTRegistrations.AddAsync(registration);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex,
                    "Database error while creating GST registration for GSTIN {GSTIN}",
                    gstin);

                throw new InvalidOperationException(
                    "Database error while saving GST registration: " +
                    (ex.InnerException?.Message ?? ex.Message),
                    ex);
            }

            return MapToResponse(registration);
        }

        // UPDATE GST REGISTRATION
        public async Task<ClientGSTRegistrationResponseDto?> UpdateAsync(
            int id,
            ClientGSTRegistrationUpdateDto dto,
            int tenantId,
            string? userId)
        {
            if (dto == null)
                throw new ArgumentException("Invalid request.");

            var registration = await _context.ClientGSTRegistrations
                .FirstOrDefaultAsync(x =>
                    x.GSTRegistrationId == id &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted);

            if (registration == null)
                return null;

            var gstin = dto.GSTIN?.Trim().ToUpperInvariant()
                ?? string.Empty;

            var legalName = dto.LegalName?.Trim()
                ?? string.Empty;

            var registrationType = dto.RegistrationType?.Trim()
                ?? string.Empty;

            var status = string.IsNullOrWhiteSpace(dto.Status)
                ? "Active"
                : dto.Status.Trim();

            if (string.IsNullOrWhiteSpace(gstin) || gstin.Length != 15)
                throw new ArgumentException(
                    "Enter a valid 15-character GSTIN.");

            if (string.IsNullOrWhiteSpace(legalName))
                throw new ArgumentException("Legal name is required.");

            if (string.IsNullOrWhiteSpace(registrationType))
                throw new ArgumentException(
                    "Registration type is required.");

            var gstinExists = await _context.ClientGSTRegistrations
                .AnyAsync(x =>
                    x.TenantId == tenantId &&
                    x.GSTIN == gstin &&
                    x.GSTRegistrationId != id);

            if (gstinExists)
                throw new InvalidOperationException(
                    "This GSTIN is already registered for this tenant.");

            var clientExists = await _context.Clients
                .AnyAsync(x =>
                    x.Id == dto.ClientId &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted);

            if (!clientExists)
                throw new ArgumentException(
                    "Select a valid active client.");

            var stateExists = await _context.States
                .AnyAsync(x =>
                    x.StateId == dto.StateId &&
                    x.IsActive &&
                    !x.IsDeleted);

            if (!stateExists)
                throw new ArgumentException(
                    "Select a valid active state.");

            registration.ClientId = dto.ClientId;

            registration.GSTIN = gstin;
            registration.LegalName = legalName;

            registration.TradeName =
                string.IsNullOrWhiteSpace(dto.TradeName)
                    ? null
                    : dto.TradeName.Trim();

            registration.RegistrationType = registrationType;
            registration.RegistrationDate = dto.RegistrationDate;
            registration.StateId = dto.StateId;

            registration.IsComposition = dto.IsComposition;

            registration.IsReverseChargeApplicable =
                dto.IsReverseChargeApplicable;

            registration.FilingFrequency =
                string.IsNullOrWhiteSpace(dto.FilingFrequency)
                    ? null
                    : dto.FilingFrequency.Trim();

            registration.IsPrimary = dto.IsPrimary;
            registration.Status = status;

            registration.UpdatedAt = DateTime.Now;
            registration.UpdatedBy = userId;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex,
                    "Database error while updating GST registration ID {Id}",
                    id);

                throw new InvalidOperationException(
                    "Database error while updating GST registration: " +
                    (ex.InnerException?.Message ?? ex.Message),
                    ex);
            }

            return MapToResponse(registration);
        }

        // SOFT DELETE GST REGISTRATION
        public async Task<bool> DeleteAsync(
            int id,
            int tenantId,
            string? userId)
        {
            var registration = await _context.ClientGSTRegistrations
                .FirstOrDefaultAsync(x =>
                    x.GSTRegistrationId == id &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted);

            if (registration == null)
                return false;

            registration.IsDeleted = true;
            registration.IsActive = false;

            registration.UpdatedAt = DateTime.Now;
            registration.UpdatedBy = userId;

            await _context.SaveChangesAsync();

            return true;
        }

        // PRIVATE: RESPONSE MAPPING
        private static ClientGSTRegistrationResponseDto MapToResponse(
            ClientGSTRegistration registration)
        {
            return new ClientGSTRegistrationResponseDto
            {
                GSTRegistrationId = registration.GSTRegistrationId,

                TenantId = registration.TenantId,
                ClientId = registration.ClientId,

                GSTIN = registration.GSTIN,
                LegalName = registration.LegalName,
                TradeName = registration.TradeName,

                RegistrationType = registration.RegistrationType,
                RegistrationDate = registration.RegistrationDate,
                StateId = registration.StateId,

                IsComposition = registration.IsComposition,

                IsReverseChargeApplicable =
                    registration.IsReverseChargeApplicable,

                FilingFrequency = registration.FilingFrequency,

                IsPrimary = registration.IsPrimary,
                Status = registration.Status,

                IsActive = registration.IsActive,
                IsDeleted = registration.IsDeleted,

                CreatedAt = registration.CreatedAt,
                CreatedBy = registration.CreatedBy,

                UpdatedAt = registration.UpdatedAt,
                UpdatedBy = registration.UpdatedBy
            };
        }
    }
}