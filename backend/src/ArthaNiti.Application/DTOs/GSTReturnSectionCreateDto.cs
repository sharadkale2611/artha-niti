namespace ArthaNiti.Application.DTOs.GSTReturnSections
{
    public class GSTReturnSectionCreateDto
    {
        public int GSTReturnId { get; set; }

        public string SectionCode { get; set; } = string.Empty;

        public string? SectionName { get; set; }

        public string? SupplyType { get; set; }

        public int TotalRecords { get; set; } = 0;

        public decimal TaxableValue { get; set; } = 0;

        public decimal IGSTAmount { get; set; } = 0;

        public decimal CGSTAmount { get; set; } = 0;

        public decimal SGSTAmount { get; set; } = 0;

        public decimal CESSAmount { get; set; } = 0;

        public string? OtherDetails { get; set; }

        public bool IsActive { get; set; } = true;
    }
}