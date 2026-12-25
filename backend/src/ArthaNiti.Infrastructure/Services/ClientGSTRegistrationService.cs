
using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ArthaNiti.Infrastructure.Services
{
    public class ClientGSTRegistrationService
        : IClientGSTRegistrationService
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

        // ==========================================
        // GET ALL GST REGISTRATIONS
        // ==========================================

        public async Task<IEnumerable<ClientGSTRegistrationResponseDto>>
            GetAllAsync(int tenantId)
        {
            var registrations = await _context.ClientGSTRegistrations
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    !x.IsDeleted)
                .OrderByDescending(x => x.IsPrimary)
                .ThenByDescending(x => x.CreatedAt)
                .ToListAsync();

            return registrations.Select(MapToResponse);
        }

        // ==========================================
        // GET GST REGISTRATION BY ID
        // ==========================================

        public async Task<ClientGSTRegistrationResponseDto?>
            GetByIdAsync(int id, int tenantId)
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

        // ==========================================
        // GET REGISTRATIONS BY CLIENT ID
        // ==========================================

        public async Task<IEnumerable<ClientGSTRegistrationResponseDto>>
            GetByClientIdAsync(int clientId, int tenantId)
        {
            var clientExists = await _context.Clients
                .AnyAsync(x =>
                    x.Id == clientId &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted);

            if (!clientExists)
            {
                throw new KeyNotFoundException(
                    "Client not found or does not belong to this tenant.");
            }

            var registrations = await _context.ClientGSTRegistrations
                .AsNoTracking()
                .Where(x =>
                    x.ClientId == clientId &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted)
                .OrderByDescending(x => x.IsPrimary)
                .ThenByDescending(x => x.CreatedAt)
                .ToListAsync();

            return registrations.Select(MapToResponse);
        }

        // ==========================================
        // GET GST REGISTRATION SUMMARY
        // ==========================================

        public async Task<GSTRegistrationSummaryDto> GetSummaryAsync(
            int tenantId,
            int? clientId)
        {
            var query = _context.ClientGSTRegistrations
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    x.IsActive &&
                    !x.IsDeleted);

            if (clientId.HasValue)
            {
                var clientExists = await _context.Clients
                    .AnyAsync(x =>
                        x.Id == clientId.Value &&
                        x.TenantId == tenantId &&
                        !x.IsDeleted);

                if (!clientExists)
                {
                    throw new KeyNotFoundException(
                        "Client not found or does not belong to this tenant.");
                }

                query = query.Where(x =>
                    x.ClientId == clientId.Value);
            }

            return new GSTRegistrationSummaryDto
            {
                TotalRegistrations = await query.CountAsync(),

                PrimaryRegistrations = await query.CountAsync(
                    x => x.IsPrimary),

                RegularRegistrations = await query.CountAsync(
                    x => !x.IsComposition),

                CompositionRegistrations = await query.CountAsync(
                    x => x.IsComposition)
            };
        }

        // ==========================================
        // CREATE GST REGISTRATION
        // ==========================================

        public async Task<ClientGSTRegistrationResponseDto> CreateAsync(
            ClientGSTRegistrationCreateDto dto,
            int tenantId,
            string? userId)
        {
            if (dto == null)
            {
                throw new ArgumentException("Invalid request.");
            }

            var gstin = Normalize(dto.GSTIN);
            var legalName = dto.LegalName?.Trim() ?? string.Empty;
            var registrationType = dto.RegistrationType?.Trim()
                ?? string.Empty;

            var tradeName = NormalizeOptional(dto.TradeName);
            var filingFrequency = NormalizeOptional(dto.FilingFrequency);
            var signatoryName =
                NormalizeOptional(dto.AuthorizedSignatoryName);

            var signatoryPAN =
                Normalize(dto.AuthorizedSignatoryPAN);

            var status = string.IsNullOrWhiteSpace(dto.Status)
                ? "Active"
                : dto.Status.Trim();

            // Basic validation
            ValidateGSTIN(gstin);
            ValidatePAN(signatoryPAN);

            if (string.IsNullOrWhiteSpace(legalName))
            {
                throw new ArgumentException(
                    "Legal name is required.");
            }

            if (string.IsNullOrWhiteSpace(registrationType))
            {
                throw new ArgumentException(
                    "Registration type is required.");
            }

            if (dto.ClientId <= 0)
            {
                throw new ArgumentException(
                    "A valid client is required.");
            }

            if (dto.StateId <= 0)
            {
                throw new ArgumentException(
                    "A valid state is required.");
            }

            if (dto.IsPrimary && !dto.IsActive)
            {
                throw new ArgumentException(
                    "An inactive registration cannot be primary.");
            }

            // Check duplicate GSTIN
            var gstinExists = await _context.ClientGSTRegistrations
                .AnyAsync(x =>
                    x.TenantId == tenantId &&
                    x.GSTIN == gstin &&
                    !x.IsDeleted);

            if (gstinExists)
            {
                throw new InvalidOperationException(
                    "This GSTIN is already registered for this tenant.");
            }

            // Validate client
            var clientExists = await _context.Clients
                .AnyAsync(x =>
                    x.Id == dto.ClientId &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted);

            if (!clientExists)
            {
                throw new ArgumentException(
                    "Select a valid active client.");
            }

            // Validate state
            var stateExists = await _context.States
                .AnyAsync(x =>
                    x.StateId == dto.StateId &&
                    x.IsActive &&
                    !x.IsDeleted);

            if (!stateExists)
            {
                throw new ArgumentException(
                    "Select a valid active state.");
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // If new registration is primary,
                // unset the previous primary for this client.
                if (dto.IsPrimary)
                {
                    await UnsetPreviousPrimaryAsync(
                        dto.ClientId,
                        tenantId,
                        0,
                        userId);
                }

                var registration = new ClientGSTRegistration
                {
                    TenantId = tenantId,
                    ClientId = dto.ClientId,

                    GSTIN = gstin,
                    LegalName = legalName,
                    TradeName = tradeName,

                    RegistrationType = registrationType,
                    RegistrationDate = dto.RegistrationDate,
                    StateId = dto.StateId,

                    IsComposition = dto.IsComposition,
                    IsReverseChargeApplicable =
                        dto.IsReverseChargeApplicable,

                    FilingFrequency = filingFrequency,

                    IsPrimary = dto.IsPrimary,

                    AuthorizedSignatoryName = signatoryName,
                    AuthorizedSignatoryPAN = signatoryPAN,

                    Status = status,
                    IsActive = dto.IsActive,
                    IsDeleted = false,

                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId
                };

                await _context.ClientGSTRegistrations.AddAsync(
                    registration);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return MapToResponse(registration);
            }
            catch (DbUpdateException ex)
            {
                await transaction.RollbackAsync();

                _logger.LogError(
                    ex,
                    "Database error while creating GST registration for GSTIN {GSTIN}",
                    gstin);

                throw new InvalidOperationException(
                    "Unable to save GST registration. Please check the registration details.",
                    ex);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // ==========================================
        // UPDATE GST REGISTRATION
        // ==========================================

        public async Task<ClientGSTRegistrationResponseDto?>
            UpdateAsync(
                int id,
                ClientGSTRegistrationUpdateDto dto,
                int tenantId,
                string? userId)
        {
            if (dto == null)
            {
                throw new ArgumentException("Invalid request.");
            }

            var registration = await _context.ClientGSTRegistrations
                .FirstOrDefaultAsync(x =>
                    x.GSTRegistrationId == id &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted);

            if (registration == null)
            {
                return null;
            }

            var gstin = Normalize(dto.GSTIN);
            var legalName = dto.LegalName?.Trim() ?? string.Empty;
            var registrationType = dto.RegistrationType?.Trim()
                ?? string.Empty;

            var tradeName = NormalizeOptional(dto.TradeName);
            var filingFrequency = NormalizeOptional(dto.FilingFrequency);
            var signatoryName =
                NormalizeOptional(dto.AuthorizedSignatoryName);

            var signatoryPAN =
                Normalize(dto.AuthorizedSignatoryPAN);

            var status = string.IsNullOrWhiteSpace(dto.Status)
                ? "Active"
                : dto.Status.Trim();

            // Validation
            ValidateGSTIN(gstin);
            ValidatePAN(signatoryPAN);

            if (string.IsNullOrWhiteSpace(legalName))
            {
                throw new ArgumentException(
                    "Legal name is required.");
            }

            if (string.IsNullOrWhiteSpace(registrationType))
            {
                throw new ArgumentException(
                    "Registration type is required.");
            }

            if (dto.ClientId <= 0)
            {
                throw new ArgumentException(
                    "A valid client is required.");
            }

            if (dto.StateId <= 0)
            {
                throw new ArgumentException(
                    "A valid state is required.");
            }

            if (dto.IsPrimary && !dto.IsActive)
            {
                throw new ArgumentException(
                    "An inactive registration cannot be primary.");
            }

            // Check duplicate GSTIN
            var gstinExists = await _context.ClientGSTRegistrations
                .AnyAsync(x =>
                    x.TenantId == tenantId &&
                    x.GSTIN == gstin &&
                    x.GSTRegistrationId != id &&
                    !x.IsDeleted);

            if (gstinExists)
            {
                throw new InvalidOperationException(
                    "This GSTIN is already registered for this tenant.");
            }

            // Validate client
            var clientExists = await _context.Clients
                .AnyAsync(x =>
                    x.Id == dto.ClientId &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted);

            if (!clientExists)
            {
                throw new ArgumentException(
                    "Select a valid active client.");
            }

            // Validate state
            var stateExists = await _context.States
                .AnyAsync(x =>
                    x.StateId == dto.StateId &&
                    x.IsActive &&
                    !x.IsDeleted);

            if (!stateExists)
            {
                throw new ArgumentException(
                    "Select a valid active state.");
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // If this registration is becoming primary,
                // unset the previous primary for the target client.
                if (dto.IsPrimary)
                {
                    await UnsetPreviousPrimaryAsync(
                        dto.ClientId,
                        tenantId,
                        id,
                        userId);
                }

                registration.ClientId = dto.ClientId;

                registration.GSTIN = gstin;
                registration.LegalName = legalName;
                registration.TradeName = tradeName;

                registration.RegistrationType = registrationType;
                registration.RegistrationDate = dto.RegistrationDate;
                registration.StateId = dto.StateId;

                registration.IsComposition = dto.IsComposition;

                registration.IsReverseChargeApplicable =
                    dto.IsReverseChargeApplicable;

                registration.FilingFrequency = filingFrequency;

                registration.IsPrimary = dto.IsPrimary;

                registration.AuthorizedSignatoryName = signatoryName;
                registration.AuthorizedSignatoryPAN = signatoryPAN;

                registration.Status = status;
                registration.IsActive = dto.IsActive;

                registration.UpdatedAt = DateTime.UtcNow;
                registration.UpdatedBy = userId;

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return MapToResponse(registration);
            }
            catch (DbUpdateException ex)
            {
                await transaction.RollbackAsync();

                _logger.LogError(
                    ex,
                    "Database error while updating GST registration ID {Id}",
                    id);

                throw new InvalidOperationException(
                    "Unable to update GST registration. Please check the registration details.",
                    ex);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // ==========================================
        // SOFT DELETE GST REGISTRATION
        // ==========================================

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
            {
                return false;
            }

            registration.IsDeleted = true;
            registration.IsActive = false;
            registration.IsPrimary = false;

            registration.UpdatedAt = DateTime.UtcNow;
            registration.UpdatedBy = userId;

            await _context.SaveChangesAsync();

            return true;
        }

        // ==========================================
        // UNSET PREVIOUS PRIMARY REGISTRATION
        // ==========================================

        private async Task UnsetPreviousPrimaryAsync(
            int clientId,
            int tenantId,
            int currentRegistrationId,
            string? userId)
        {
            var previousPrimary = await _context.ClientGSTRegistrations
                .Where(x =>
                    x.TenantId == tenantId &&
                    x.ClientId == clientId &&
                    x.IsPrimary &&
                    x.IsActive &&
                    !x.IsDeleted &&
                    x.GSTRegistrationId != currentRegistrationId)
                .ToListAsync();

            foreach (var item in previousPrimary)
            {
                item.IsPrimary = false;
                item.UpdatedAt = DateTime.UtcNow;
                item.UpdatedBy = userId;
            }

            if (previousPrimary.Count > 0)
            {
                await _context.SaveChangesAsync();
            }
        }

        // ==========================================
        // GSTIN VALIDATION
        // ==========================================

        private static void ValidateGSTIN(string gstin)
        {
            if (string.IsNullOrWhiteSpace(gstin))
            {
                throw new ArgumentException("GSTIN is required.");
            }

            // Structural GSTIN validation.
            // Does not verify the GST Portal registration.
            //var pattern =
            //    @"^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z][0-9A-Z]Z[0-9A-Z]$";

            //if (!Regex.IsMatch(gstin, pattern))
            //{
            //    throw new ArgumentException(
            //        "Enter a valid 15-character GSTIN.");
            //}
        }

        // ==========================================
        // PAN VALIDATION
        // ==========================================

        private static void ValidatePAN(string? pan)
        {
            if (string.IsNullOrWhiteSpace(pan))
            {
                return;
            }

            var pattern = @"^[A-Z]{5}[0-9]{4}[A-Z]$";

            if (!Regex.IsMatch(pan, pattern))
            {
                throw new ArgumentException(
                    "Enter a valid 10-character PAN.");
            }
        }

        // ==========================================
        // STRING NORMALIZATION
        // ==========================================

        private static string Normalize(string? value)
        {
            return value?.Trim().ToUpperInvariant()
                ?? string.Empty;
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }

        // ==========================================
        // RESPONSE MAPPING
        // ==========================================

        private static ClientGSTRegistrationResponseDto MapToResponse(
            ClientGSTRegistration registration)
        {
            return new ClientGSTRegistrationResponseDto
            {
                GSTRegistrationId =
                    registration.GSTRegistrationId,

                TenantId = registration.TenantId,
                ClientId = registration.ClientId,

                GSTIN = registration.GSTIN,
                LegalName = registration.LegalName,
                TradeName = registration.TradeName,

                RegistrationType = registration.RegistrationType,
                RegistrationDate = registration.RegistrationDate,
                StateId = registration.StateId,

                // StateName will be populated when the
                // actual State entity display-name property
                // is confirmed and the query is extended.
                //StateName = null,

                IsComposition = registration.IsComposition,

                IsReverseChargeApplicable =
                    registration.IsReverseChargeApplicable,

                FilingFrequency = registration.FilingFrequency,

                IsPrimary = registration.IsPrimary,

                AuthorizedSignatoryName =
                    registration.AuthorizedSignatoryName,

                AuthorizedSignatoryPAN =
                    registration.AuthorizedSignatoryPAN,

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
