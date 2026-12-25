using Microsoft.AspNetCore.Http;

namespace ArthaNiti.Application.DTOs.GSTAttachments
{
    public class GSTAttachmentCreateDto
    {
        public int ClientId { get; set; }

        public string ReferenceType { get; set; } = string.Empty;

        public int ReferenceId { get; set; }

        public string? DocumentType { get; set; }

        public IFormFile? Attachment { get; set; }

        public bool IsActive { get; set; } = true;
    }
}