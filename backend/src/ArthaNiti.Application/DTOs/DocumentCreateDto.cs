
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ArthaNiti.Application.DTOs
{
    public class DocumentCreateDto
    {
        public long DocumentFolderId { get; set; }

        public long ClientId { get; set; }

        public int DocumentTypeId { get; set; }

        [Required]
        [StringLength(255)]
        public string FileName { get; set; } = string.Empty;

        //[Required]
        //[StringLength(500)]
        //public string FilePath { get; set; } = string.Empty;
        [Required]
        public IFormFile FilePath { get; set; } = null!;


        [Required]
        [StringLength(80)]
        public string MimeType { get; set; } = string.Empty;

        public int SizeKb { get; set; }

        public int FinancialYearId { get; set; }

        public int Status { get; set; } = 2;

       

        public bool IsActive { get; set; } = true;
    }
}
