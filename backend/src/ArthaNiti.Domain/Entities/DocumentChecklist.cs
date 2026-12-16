using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Domain.Entities
{
    public class DocumentChecklist
    {
        public long DocumentChecklistId { get; set; }

        public int TenantId { get; set; }

        public long? ClientId { get; set; }

        public long? ServiceId { get; set; }

        public string Name { get; set; } = string.Empty;

        public DateTime? DueDate { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}