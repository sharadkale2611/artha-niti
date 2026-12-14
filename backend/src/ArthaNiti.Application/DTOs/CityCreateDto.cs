using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ArthaNiti.Application.DTOs
{
    public class CityCreateDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int StateId { get; set; }

        [Required]
        [MaxLength(150)]
        public string CityName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}
