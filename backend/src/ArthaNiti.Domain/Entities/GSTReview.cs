using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArthaNiti.Domain.Entities;

public class GSTReview
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int GSTReviewId { get; set; }

    public int TenantId { get; set; }
    public int ClientId { get; set; }
    public int GSTReturnId { get; set; }

    [Required]
    [Column(TypeName = "varchar(30)")]
    public string ReviewLevel { get; set; } = "Self";

    public int? ReviewerId { get; set; }

    [Required]
    [Column(TypeName = "varchar(30)")]
    public string Decision { get; set; } = "Pending";

    [Column(TypeName = "nvarchar(1000)")]
    public string? Comments { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "datetime")]
    public DateTime? DueDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ReviewedAt { get; set; }

    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "varchar(450)")]
    public string? CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    [Column(TypeName = "varchar(450)")]
    public string? UpdatedBy { get; set; }
}
