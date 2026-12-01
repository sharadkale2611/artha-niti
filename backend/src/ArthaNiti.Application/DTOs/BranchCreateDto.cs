
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ArthaNiti.Application.Branches.DTOs;

public class BranchCreateDto
{
    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public int CityId { get; set; }

    [StringLength(500)]
    public string? Address { get; set; }

    [EmailAddress]
    [StringLength(150)]
    public string? Email { get; set; }

    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    [Required]
    [StringLength(100)]
    public string BranchType { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public IFormFile? Logo { get; set; }
}
