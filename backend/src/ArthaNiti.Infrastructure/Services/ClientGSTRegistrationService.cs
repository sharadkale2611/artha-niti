using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Infrastructure.Services
{
    public class ClientGSTRegistrationService : IClientGSTRegistrationService
    {
        private readonly ArthaNitiDbContext _context;

        public ClientGSTRegistrationService(ArthaNitiDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // GET ALL GST REGISTRATIONS
        // ==========================================

        public async Task<IEnumerable<ClientGSTRegistrationResponseDto>> GetAllAsync(
            long tenantId)
        {
            var registrations = await _context.ClientGSTRegistrations
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            return registrations.Select(MapToResponse).ToList();
        }

        // ==========================================
        // GET GST REGISTRATION BY ID
        // ==========================================

        public async Task<ClientGSTRegistrationResponseDto?> GetByIdAsync(
            long id,
            long tenantId)
        {
            var registration = await _context.ClientGSTRegistrations
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.GSTRegistrationId == id &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted);

            if (registration == null)
                return null;

            return MapToResponse(registration);
        }

        // ==========================================
        // CREATE GST REGISTRATION
        // ==========================================

        public async Task<ClientGSTRegistrationResponseDto> CreateAsync(
            ClientGSTRegistrationCreateDto dto,
            long tenantId,
            string? userId)
        {
            var gstin = dto.GSTIN?.Trim().ToUpperInvariant() ?? string.Empty;
            var legalName = dto.LegalName?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(gstin))
                throw new ArgumentException("GSTIN is required.");

            if (gstin.Length != 15)
                throw new ArgumentException(
                    "GSTIN must contain exactly 15 characters.");

            if (string.IsNullOrWhiteSpace(legalName))
                throw new ArgumentException("Legal name is required.");

            // Check duplicate GSTIN
            var gstinExists = await _context.ClientGSTRegistrations
                .AnyAsync(x =>
                    x.TenantId == tenantId &&
                    x.GSTIN == gstin);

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
                    //x.IsActive &&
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

            var registration = new ClientGSTRegistration
            {
                TenantId = tenantId,
                ClientId = dto.ClientId,

                GSTIN = gstin,
                LegalName = legalName,
                TradeName = dto.TradeName?.Trim(),

                RegistrationType = dto.RegistrationType.Trim(),
                RegistrationDate = dto.RegistrationDate,
                StateId = dto.StateId,

                IsComposition = dto.IsComposition,
                IsReverseChargeApplicable =
                    dto.IsReverseChargeApplicable,

                FilingFrequency = dto.FilingFrequency?.Trim(),

                IsPrimary = dto.IsPrimary,
                Status = dto.Status.Trim(),

                IsActive = true,
                IsDeleted = false,

                CreatedAt = DateTime.Now,
                CreatedBy = userId
            };

            await _context.ClientGSTRegistrations.AddAsync(registration);
            await _context.SaveChangesAsync();

            return MapToResponse(registration);
        }

        // ==========================================
        // UPDATE GST REGISTRATION
        // ==========================================

        public async Task<ClientGSTRegistrationResponseDto?> UpdateAsync(
            long id,
            ClientGSTRegistrationUpdateDto dto,
            long tenantId,
            string? userId)
        {
            var registration = await _context.ClientGSTRegistrations
                .FirstOrDefaultAsync(x =>
                    x.GSTRegistrationId == id &&
                    x.TenantId == tenantId &&
                    !x.IsDeleted);

            if (registration == null)
                return null;

            var gstin = dto.GSTIN?.Trim().ToUpperInvariant() ?? string.Empty;
            var legalName = dto.LegalName?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(gstin) || gstin.Length != 15)
                throw new ArgumentException(
                    "Enter a valid 15-character GSTIN.");

            if (string.IsNullOrWhiteSpace(legalName))
                throw new ArgumentException("Legal name is required.");

            // Check duplicate GSTIN excluding current record
            var gstinExists = await _context.ClientGSTRegistrations
                .AnyAsync(x =>
                    x.TenantId == tenantId &&
                    x.GSTIN == gstin &&
                    x.GSTRegistrationId != id);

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
                    //x.IsActive &&
                    !x.IsDeleted);

            if (!clientExists)
                throw new ArgumentException("Select a valid active client.");

            // Validate state
            var stateExists = await _context.States
                .AnyAsync(x =>
                    x.StateId == dto.StateId &&
                    x.IsActive &&
                    !x.IsDeleted);

            if (!stateExists)
                throw new ArgumentException("Select a valid active state.");

            registration.ClientId = dto.ClientId;
            registration.GSTIN = gstin;
            registration.LegalName = legalName;
            registration.TradeName = dto.TradeName?.Trim();

            registration.RegistrationType = dto.RegistrationType.Trim();
            registration.RegistrationDate = dto.RegistrationDate;
            registration.StateId = dto.StateId;

            registration.IsComposition = dto.IsComposition;
            registration.IsReverseChargeApplicable =
                dto.IsReverseChargeApplicable;

            registration.FilingFrequency = dto.FilingFrequency?.Trim();

            registration.IsPrimary = dto.IsPrimary;
            registration.Status = dto.Status.Trim();

            registration.UpdatedAt = DateTime.Now;
            registration.UpdatedBy = userId;

            await _context.SaveChangesAsync();

            return MapToResponse(registration);
        }

        // ==========================================
        // SOFT DELETE GST REGISTRATION
        // ==========================================

        public async Task<bool> DeleteAsync(
            long id,
            long tenantId,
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

        // ==========================================
        // PRIVATE: RESPONSE MAPPING
        // ==========================================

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
