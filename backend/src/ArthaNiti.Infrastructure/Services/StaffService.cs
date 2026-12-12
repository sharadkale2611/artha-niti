using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace ArthaNiti.Infrastructure.Services
{
    public class StaffService : IStaffService
    {
        private readonly ArthaNitiDbContext _context;
        private readonly ILogger<StaffService> _logger;

        public StaffService(
            ArthaNitiDbContext context,
            ILogger<StaffService> logger)
        {
            _context = context;
            _logger = logger;
        }

        // =========================================================
        // GET ALL
        // =========================================================
        public async Task<IEnumerable<StaffResponseDto>> GetAllAsync()
        {
            var staffList = await _context.Staff
                .AsNoTracking()
                .Where(x => !x.IsDeleted)
                .OrderBy(x => x.StaffId)
                .ToListAsync();

            return staffList.Select(MapToResponse);
        }

        // =========================================================
        // GET BY TENANT ID
        // =========================================================
        public async Task<IEnumerable<StaffResponseDto>> GetByTenantIdAsync(
            int tenantId)
        {
            var staffList = await _context.Staff
                .AsNoTracking()
                .Where(x =>
                    x.TenantId == tenantId &&
                    !x.IsDeleted)
                .OrderBy(x => x.StaffId)
                .ToListAsync();

            return staffList.Select(MapToResponse);
        }

        // =========================================================
        // GET BY ID
        // =========================================================
        public async Task<StaffResponseDto?> GetByIdAsync(int id)
        {
            var staff = await _context.Staff
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.StaffId == id &&
                    !x.IsDeleted);

            return staff == null ? null : MapToResponse(staff);
        }

        // =========================================================
        // CREATE
        // =========================================================
        public async Task<StaffResponseDto> CreateAsync(
            StaffCreateDto dto,
            string? createdBy)
        {
            var employeeCode = dto.EmployeeCode.Trim().ToUpperInvariant();
            var firstName = dto.FirstName.Trim();
            var lastName = dto.LastName.Trim();
            var email = dto.Email.Trim().ToLowerInvariant();
            var mobile = dto.Mobile.Trim();

            ValidateStaff(
                employeeCode,
                firstName,
                lastName,
                email,
                mobile,
                dto.DateOfJoining,
                dto.DateOfBirth,
                dto.EmploymentType);

            var employeeCodeExists = await _context.Staff
                .AnyAsync(x =>
                    x.TenantId == dto.TenantId &&
                    x.EmployeeCode == employeeCode &&
                    !x.IsDeleted);

            if (employeeCodeExists)
            {
                throw new InvalidOperationException(
                    $"Employee code '{employeeCode}' already exists.");
            }

            var emailExists = await _context.Staff
                .AnyAsync(x =>
                    x.TenantId == dto.TenantId &&
                    x.Email == email &&
                    !x.IsDeleted);

            if (emailExists)
            {
                throw new InvalidOperationException(
                    $"Staff email '{email}' already exists.");
            }

            var staff = new Staff
            {
                TenantId = dto.TenantId,

                EmployeeCode = employeeCode,

                FirstName = firstName,
                LastName = lastName,

                Email = email,
                Mobile = mobile,

                Gender = dto.Gender?.Trim(),

                DateOfBirth = dto.DateOfBirth,
                DateOfJoining = dto.DateOfJoining,

                ReportingTo = dto.ReportingTo,

                EmploymentType = dto.EmploymentType?.Trim(),

                Address = dto.Address?.Trim(),
                ProfilePhoto = dto.ProfilePhoto?.Trim(),

                IsActive = true,
                IsDeleted = false,

                CreatedAt = DateTime.UtcNow,
                CreatedBy = createdBy
            };

            _context.Staff.Add(staff);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Staff {EmployeeCode} created successfully.",
                staff.EmployeeCode);

            return MapToResponse(staff);
        }

        // =========================================================
        // UPDATE
        // =========================================================
        public async Task<StaffResponseDto?> UpdateAsync(
            int id,
            StaffUpdateDto dto,
            string? updatedBy)
        {
            var staff = await _context.Staff
                .FirstOrDefaultAsync(x =>
                    x.StaffId == id &&
                    !x.IsDeleted);

            if (staff == null)
                return null;

            var employeeCode = dto.EmployeeCode.Trim().ToUpperInvariant();
            var firstName = dto.FirstName.Trim();
            var lastName = dto.LastName.Trim();
            var email = dto.Email.Trim().ToLowerInvariant();
            var mobile = dto.Mobile.Trim();

            ValidateStaff(
                employeeCode,
                firstName,
                lastName,
                email,
                mobile,
                dto.DateOfJoining,
                dto.DateOfBirth,
                dto.EmploymentType);

            var employeeCodeExists = await _context.Staff
                .AnyAsync(x =>
                    x.TenantId == staff.TenantId &&
                    x.EmployeeCode == employeeCode &&
                    x.StaffId != id &&
                    !x.IsDeleted);

            if (employeeCodeExists)
            {
                throw new InvalidOperationException(
                    $"Employee code '{employeeCode}' already exists.");
            }

            var emailExists = await _context.Staff
                .AnyAsync(x =>
                    x.TenantId == staff.TenantId &&
                    x.Email == email &&
                    x.StaffId != id &&
                    !x.IsDeleted);

            if (emailExists)
            {
                throw new InvalidOperationException(
                    $"Staff email '{email}' already exists.");
            }

            staff.EmployeeCode = employeeCode;

            staff.FirstName = firstName;
            staff.LastName = lastName;

            staff.Email = email;
            staff.Mobile = mobile;

            staff.Gender = dto.Gender?.Trim();

            staff.DateOfBirth = dto.DateOfBirth;
            staff.DateOfJoining = dto.DateOfJoining;

            staff.ReportingTo = dto.ReportingTo;

            staff.EmploymentType = dto.EmploymentType?.Trim();

            staff.Address = dto.Address?.Trim();
            staff.ProfilePhoto = dto.ProfilePhoto?.Trim();

            staff.IsActive = dto.IsActive;

            staff.UpdatedAt = DateTime.UtcNow;
            staff.UpdatedBy = updatedBy;

            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Staff {Id} updated successfully.",
                id);

            return MapToResponse(staff);
        }

        // =========================================================
        // DELETE (SOFT DELETE)
        // =========================================================
        public async Task<bool> DeleteAsync(
            int id,
            string? deletedBy)
        {
            var staff = await _context.Staff
                .FirstOrDefaultAsync(x =>
                    x.StaffId == id &&
                    !x.IsDeleted);

            if (staff == null)
                return false;

            staff.IsDeleted = true;
            staff.IsActive = false;

            staff.UpdatedAt = DateTime.UtcNow;
            staff.UpdatedBy = deletedBy;

            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Staff {Id} soft deleted successfully.",
                id);

            return true;
        }

        // =========================================================
        // VALIDATION
        // =========================================================
        private static void ValidateStaff(
            string employeeCode,
            string firstName,
            string lastName,
            string email,
            string mobile,
            DateTime dateOfJoining,
            DateTime? dateOfBirth,
            string? employmentType)
        {
            if (string.IsNullOrWhiteSpace(employeeCode))
                throw new InvalidOperationException(
                    "Employee code is required.");

            if (employeeCode.Length > 50)
                throw new InvalidOperationException(
                    "Employee code cannot exceed 50 characters.");

            if (string.IsNullOrWhiteSpace(firstName))
                throw new InvalidOperationException(
                    "First name is required.");

            if (firstName.Length > 100)
                throw new InvalidOperationException(
                    "First name cannot exceed 100 characters.");

            if (string.IsNullOrWhiteSpace(lastName))
                throw new InvalidOperationException(
                    "Last name is required.");

            if (lastName.Length > 100)
                throw new InvalidOperationException(
                    "Last name cannot exceed 100 characters.");

            if (string.IsNullOrWhiteSpace(email))
                throw new InvalidOperationException(
                    "Email is required.");

            if (email.Length > 150 ||
                !new System.ComponentModel.DataAnnotations.EmailAddressAttribute()
                    .IsValid(email))
                throw new InvalidOperationException(
                    "Please enter a valid email address.");

            if (string.IsNullOrWhiteSpace(mobile))
                throw new InvalidOperationException(
                    "Mobile number is required.");

            if (mobile.Length > 20)
                throw new InvalidOperationException(
                    "Mobile number cannot exceed 20 characters.");

            if (dateOfJoining == default)
                throw new InvalidOperationException(
                    "Date of joining is required.");

            if (dateOfBirth.HasValue &&
                dateOfBirth.Value.Date > DateTime.UtcNow.Date)
                throw new InvalidOperationException(
                    "Date of birth cannot be in the future.");

            if (dateOfJoining.Date > DateTime.UtcNow.Date)
                throw new InvalidOperationException(
                    "Date of joining cannot be in the future.");

            if (!string.IsNullOrWhiteSpace(employmentType) &&
                employmentType.Length > 50)
                throw new InvalidOperationException(
                    "Employment type cannot exceed 50 characters.");
        }

        // =========================================================
        // MAPPING
        // =========================================================
        private static StaffResponseDto MapToResponse(Staff staff)
        {
            return new StaffResponseDto
            {
                StaffId = staff.StaffId,

                TenantId = staff.TenantId,

                EmployeeCode = staff.EmployeeCode,

                FirstName = staff.FirstName,
                LastName = staff.LastName,

                Email = staff.Email,
                Mobile = staff.Mobile,

                Gender = staff.Gender,

                DateOfBirth = staff.DateOfBirth,
                DateOfJoining = staff.DateOfJoining,

                ReportingTo = staff.ReportingTo,

                EmploymentType = staff.EmploymentType,

                Address = staff.Address,
                ProfilePhoto = staff.ProfilePhoto,

                IsActive = staff.IsActive,
                IsDeleted = staff.IsDeleted,

                CreatedAt = staff.CreatedAt,
                CreatedBy = staff.CreatedBy,

                UpdatedAt = staff.UpdatedAt,
                UpdatedBy = staff.UpdatedBy
            };
        }
    }
}
