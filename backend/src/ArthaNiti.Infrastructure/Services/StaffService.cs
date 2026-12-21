using ArthaNiti.Application.DTOs;
using ArthaNiti.Application.Interfaces;
using ArthaNiti.Domain.Entities;
using ArthaNiti.Infrastructure.Persistence;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Identity;
using ArthaNiti.Infrastructure.Identity;
using System.Linq;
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
        private readonly UserManager<AppUser> _userManager;

        private const string DefaultPassword = "Staff@123";

        public StaffService(
            ArthaNitiDbContext context,
            ILogger<StaffService> logger,
              UserManager<AppUser> userManager)
        {
            _context = context;
            _logger = logger;
            _userManager = userManager;
        }

        // =========================================================
        // GET ALL
        // =========================================================
        public async Task<IEnumerable<StaffResponseDto>> GetAllAsync(int tenantId)
        {
            var staffList = await _context.Staff
                .AsNoTracking()
                .Where(x => x.TenantId == tenantId && !x.IsDeleted)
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
        public async Task<StaffResponseDto?> GetByIdAsync(int id, int tenantId)
        {
            var staff = await _context.Staff
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.StaffId == id && x.TenantId == tenantId &&
                    !x.IsDeleted);

            return staff == null ? null : MapToResponse(staff);
        }

        // =========================================================
        // CREATE
        // =========================================================
        public async Task<StaffResponseDto> CreateAsync(
            StaffCreateDto dto,
            int tenantId,
            string? createdBy)
        {
            var employeeCode = string.IsNullOrWhiteSpace(dto.EmployeeCode)
                ? await GenerateEmployeeCodeAsync(tenantId)
                : dto.EmployeeCode.Trim().ToUpperInvariant();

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

            // Check duplicate employee code
            var employeeCodeExists = await _context.Staff
                .AnyAsync(x =>
                    x.TenantId == tenantId &&
                    x.EmployeeCode == employeeCode &&
                    !x.IsDeleted);

            if (employeeCodeExists)
            {
                throw new InvalidOperationException(
                    $"Employee code '{employeeCode}' already exists.");
            }

            // Check duplicate staff email
            var emailExists = await _context.Staff
                .AnyAsync(x =>
                    x.TenantId == tenantId &&
                    x.Email == email &&
                    !x.IsDeleted);

            if (emailExists)
            {
                throw new InvalidOperationException(
                    $"Staff email '{email}' already exists.");
            }

            // Check existing Identity account
            var existingUser = await _userManager.FindByEmailAsync(email);

            if (existingUser != null)
            {
                throw new InvalidOperationException(
                    $"Email '{email}' is already registered.");
            }

            // NEW: Validate tenant-specific STAFF role
            var staffRole = await _context.TenantRoles
                .FirstOrDefaultAsync(x =>
                    x.TenantId == tenantId &&
                    x.Code == "STAFF" &&
                    x.IsActive == true &&
                    x.IsDeleted == false);

            if (staffRole == null)
            {
                throw new InvalidOperationException(
                    "STAFF role is not configured for this tenant.");
            }

            // Begin database transaction
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // STEP 1: Create ASP.NET Identity User
                var user = new AppUser
                {
                    UserName = email,
                    Email = email,
                    PhoneNumber = mobile,
                    FullName = firstName + " " + lastName,
                    TenantId = tenantId
                };

                var identityResult = await _userManager.CreateAsync(
                    user,
                    DefaultPassword);

                if (!identityResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        string.Join(", ",
                            identityResult.Errors.Select(x => x.Description)));
                }

                // STEP 2: Create TenantUser membership
                var tenantUser = new TenantUser
                {
                    TenantId = tenantId,
                    UserId = user.Id,
                    IsPrimary = false,
                    Status = 1,
                    JoinedAt = DateTime.UtcNow,
                    IsActive = true,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = createdBy
                };

                _context.TenantUsers.Add(tenantUser);

                // STEP 3: Create Staff profile
                var staff = new Staff
                {
                    UserId = user.Id,
                    TenantId = tenantId,

                    EmployeeCode = employeeCode,

                    FirstName = firstName,
                    LastName = lastName,

                    Email = email,
                    Mobile = mobile,

                    Gender = dto.Gender?.Trim(),

                    DateOfBirth = dto.DateOfBirth,
                    DateOfJoining = dto.DateOfJoining,

                    EmploymentType = dto.EmploymentType?.Trim(),

                    Address = dto.Address?.Trim(),
                    ProfilePhoto = dto.ProfilePhoto?.Trim(),

                    IsActive = true,
                    IsDeleted = false,

                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = createdBy
                };

                _context.Staff.Add(staff);

                // Save records and generate TenantUserId
                await _context.SaveChangesAsync();

                // STEP 4: Assign STAFF tenant role
                var tenantUserRole = new TenantUser_Roles
                {
                    TenantId = tenantId,
                    TenantUserId = tenantUser.TenantUserId,
                    TenantRoleId = staffRole.TenantRoleId,

                    IsActive = true,
                    IsDeleted = false,

                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = createdBy
                };

                _context.TenantUser_Roles.Add(tenantUserRole);

                await _context.SaveChangesAsync();

                // STEP 5: Commit transaction
                await transaction.CommitAsync();

                _logger.LogInformation(
                    "Staff {EmployeeCode} created successfully.",
                    staff.EmployeeCode);

                return MapToResponse(staff);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                _logger.LogError(ex,
                    "Error occurred while creating staff.");

                throw;
            }
        }
        // =========================================================
        // UPDATE
        // =========================================================
        public async Task<StaffResponseDto?> UpdateAsync(
            int id,
            StaffUpdateDto dto,
            int tenantId,
            string? updatedBy)
        {
            var staff = await _context.Staff
                .FirstOrDefaultAsync(x =>
                    x.StaffId == id && x.TenantId == tenantId &&
                    !x.IsDeleted);

            if (staff == null)
                return null;

            // Get ASP.NET Identity User
            var user = await _userManager.FindByIdAsync(staff.UserId!);

            if (user == null)
            {
                throw new InvalidOperationException(
                    "Linked login account not found.");
            }
            user.FullName = dto.FirstName + " " + dto.LastName;
            user.Email = dto.Email;
            user.UserName = dto.Email;
            user.PhoneNumber = dto.Mobile;
            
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

            // Check Email in ASP.NET Identity
            var existingUser = await _userManager.FindByEmailAsync(email);

            if (existingUser != null && existingUser.Id != user.Id)
            {
                throw new InvalidOperationException(
                    $"Email '{email}' is already registered.");
            }

            // Update Identity Email
            var emailResult = await _userManager.SetEmailAsync(user, email);

            if (!emailResult.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(", ",
                        emailResult.Errors.Select(x => x.Description))
                );
            }

            // Update Identity Username
            var usernameResult = await _userManager.SetUserNameAsync(user, email);

            if (!usernameResult.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(", ",
                        usernameResult.Errors.Select(x => x.Description))
                );
            }

            // Update Identity Mobile
            var mobileResult = await _userManager.SetPhoneNumberAsync(user, mobile);

            if (!mobileResult.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(", ",
                        mobileResult.Errors.Select(x => x.Description))
                );
            }

            staff.EmployeeCode = employeeCode;

            staff.FirstName = firstName;
            staff.LastName = lastName;

            staff.Email = email;
            staff.Mobile = mobile;

            staff.Gender = dto.Gender?.Trim();

            staff.DateOfBirth = dto.DateOfBirth;
            staff.DateOfJoining = dto.DateOfJoining;

            staff.EmploymentType = dto.EmploymentType?.Trim();

            staff.Address = dto.Address?.Trim();
            staff.ProfilePhoto = dto.ProfilePhoto?.Trim();

            staff.IsActive = dto.IsActive;

            staff.UpdatedAt = DateTime.Now;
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
            int tenantId,
            string? deletedBy)
        {
            var staff = await _context.Staff
                .FirstOrDefaultAsync(x =>
                    x.StaffId == id && x.TenantId == tenantId &&
                    !x.IsDeleted);

            if (staff == null)
                return false;

            staff.IsDeleted = true;
            staff.IsActive = false;

            staff.UpdatedAt = DateTime.Now;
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
        private async Task<string> GenerateEmployeeCodeAsync(int tenantId)
        {
            var existingCodes = await _context.Staff
                .Where(x => x.TenantId == tenantId && !x.IsDeleted)
                .Select(x => x.EmployeeCode)
                .ToListAsync();

            var nextNumber = existingCodes
                .Select(code => code.StartsWith("EMP-", StringComparison.OrdinalIgnoreCase)
                    && int.TryParse(code[4..], out var number)
                        ? number
                        : 0)
                .DefaultIfEmpty(0)
                .Max() + 1;

            var employeeCode = $"EMP-{nextNumber:0000}";
            while (await _context.Staff.AnyAsync(x =>
                x.TenantId == tenantId &&
                x.EmployeeCode == employeeCode &&
                !x.IsDeleted))
            {
                nextNumber++;
                employeeCode = $"EMP-{nextNumber:0000}";
            }

            return employeeCode;
        }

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
                dateOfBirth.Value.Date > DateTime.Now.Date)
                throw new InvalidOperationException(
                    "Date of birth cannot be in the future.");

            if (dateOfJoining.Date > DateTime.Now.Date)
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
                UserId = staff.UserId,


                EmployeeCode = staff.EmployeeCode,

                FirstName = staff.FirstName,
                LastName = staff.LastName,

                Email = staff.Email,
                Mobile = staff.Mobile,

                Gender = staff.Gender,

                DateOfBirth = staff.DateOfBirth,
                DateOfJoining = staff.DateOfJoining,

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
        // =========================================================
        // GET LOGGED-IN STAFF PROFILE
        // =========================================================
        public async Task<StaffResponseDto?> GetMyProfileAsync(
            string userId,
            int tenantId)
        {
            try
            {
                var staff = await _context.Staff
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.UserId == userId &&
                        x.TenantId == tenantId &&
                        x.IsActive &&
                        !x.IsDeleted);

                return staff == null
                    ? null
                    : MapToResponse(staff);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error fetching staff profile for UserId {UserId}, TenantId {TenantId}.",
                    userId,
                    tenantId);

                throw;
            }
        }
    }
}
