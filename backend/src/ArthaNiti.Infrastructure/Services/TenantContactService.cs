using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Infrastructure.Services
{
    public class TenantContactService : ITenantContactService
    {
        private readonly ArthaNitiDbContext _context;

        public TenantContactService(ArthaNitiDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(
            int tenantId,
            TenantContactCreateDto dto,
            CancellationToken cancellationToken = default)
        {
            var contact = new TenantContact
            {
                TenantId = tenantId,
                ContactPersonName = dto.ContactPersonName.Trim(),
                Email = dto.Email.Trim(),
                PhoneNumber = dto.PhoneNumber.Trim(),
                GSTIN = dto.GSTIN?.Trim(),
                PAN = dto.PAN?.Trim(),
                City = dto.City.Trim(),
                State = dto.State?.Trim(),
                PinCode = dto.PinCode?.Trim(),
                Address = dto.Address?.Trim()
            };

            _context.TenantContacts.Add(contact);
            await _context.SaveChangesAsync(cancellationToken);

            return contact.TenantContactId;
        }
    }
}
