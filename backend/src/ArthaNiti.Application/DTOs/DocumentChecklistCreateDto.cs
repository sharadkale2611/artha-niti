using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ArthaNiti.Application.DTOs
{
    public class DocumentChecklistCreateDto
    {
        public long? ClientId { get; set; }

        public long? ServiceId { get; set; }

        public string Name { get; set; } = string.Empty;

        public DateTime? DueDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
