using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace ArthaNiti.Application.DTOs
{
    public class TaxGroupDetailCreateDto
    {
        [Required]
        public int TaxGroupId { get; set; }

        [Required]
        public int TaxRateId { get; set; }

        [Range(1, int.MaxValue)]
        public int Sequence { get; set; } = 1;

        public bool IsActive { get; set; } = true;
    }

}
