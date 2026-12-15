using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ArthaNiti.Application.DTOs
{
    public class DocumentChecklistUpdateDto
    {
        public long? ClientId { get; set; }

        public long? ServiceId { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        public DateTime? DueDate { get; set; }

        public bool IsActive { get; set; }
    }
}
