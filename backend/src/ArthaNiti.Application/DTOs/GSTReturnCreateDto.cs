namespace ArthaNiti.Application.DTOs.GSTReturns
{
    public class GSTReturnCreateDto
    {
        public long ClientId { get; set; }

        public long GSTRegistrationId { get; set; }

        public long? FinancialYearId { get; set; }

        public string ReturnType { get; set; } = string.Empty;

        public string ReturnPeriod { get; set; } = string.Empty;

        public DateTime? DueDate { get; set; }

        public int TotalInvoices { get; set; }

        public decimal TaxableValue { get; set; }

        public decimal IGSTAmount { get; set; }

        public decimal CGSTAmount { get; set; }

        public decimal SGSTAmount { get; set; }

        public decimal CESSAmount { get; set; }

        public decimal NetTaxLiability { get; set; }

        public int ReturnStatus { get; set; } = 1;

        public bool IsActive { get; set; } = true;
    }
}