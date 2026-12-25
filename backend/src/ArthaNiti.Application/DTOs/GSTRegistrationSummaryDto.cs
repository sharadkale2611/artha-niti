using System;
using System.Collections.Generic;
using System.Text;

namespace ArthaNiti.Application.DTOs
{
    public class GSTRegistrationSummaryDto
    {
        public int TotalRegistrations { get; set; }

        public int PrimaryRegistrations { get; set; }

        public int RegularRegistrations { get; set; }

        public int CompositionRegistrations { get; set; }
    }
}
