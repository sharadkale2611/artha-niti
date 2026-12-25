using System.ComponentModel.DataAnnotations;

namespace ArthaNiti.Application.DTOs.GSTReviews;

public class GSTReviewRequestDto
{
    [Range(1, int.MaxValue)]
    public int ClientId { get; set; }

    [Range(1, int.MaxValue)]
    public int GSTReturnId { get; set; }

    [Required]
    [StringLength(30)]
    [RegularExpression("^(Self|FirstLevel|SecondLevel|Final)$")]
    public string ReviewLevel { get; set; } = "Self";

    [Range(1, int.MaxValue)]
    public int? ReviewerId { get; set; }

    [Required]
    [StringLength(30)]
    [RegularExpression("^(Pending|Approved|Rejected|ChangesRequested)$")]
    public string Decision { get; set; } = "Pending";

    [StringLength(1000)]
    public string? Comments { get; set; }

    public DateTime? AssignedAt { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public bool IsActive { get; set; } = true;
}

public class GSTReviewResponseDto
{
    public int GSTReviewId { get; set; }
    public int TenantId { get; set; }
    public int ClientId { get; set; }
    public string? ClientName { get; set; }
    public int GSTReturnId { get; set; }
    public string? GSTReturn { get; set; }
    public string? ReturnPeriod { get; set; }
    public string ReviewLevel { get; set; } = string.Empty;
    public int? ReviewerId { get; set; }
    public string? ReviewerName { get; set; }
    public string Decision { get; set; } = string.Empty;
    public string? Comments { get; set; }
    public DateTime AssignedAt { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}
