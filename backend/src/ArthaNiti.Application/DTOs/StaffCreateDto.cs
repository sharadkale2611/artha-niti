using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Application.DTOs
{
    public class StaffCreateDto
    {
        public string? EmployeeCode { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Mobile { get; set; } = string.Empty;

        public string? Gender { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public DateTime DateOfJoining { get; set; }

        public string? EmploymentType { get; set; }

        public string? Address { get; set; }

        public string? ProfilePhoto { get; set; }
    }
}
