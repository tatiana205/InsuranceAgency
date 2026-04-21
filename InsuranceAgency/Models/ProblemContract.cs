using System;

namespace InsuranceAgency.Models
{
    public class ProblemContract : InsuranceContract
    {
        public string ProblemReason { get; set; }
        public DateTime DetectionDate { get; set; }
        public bool IsResolved { get; set; } = false;
    }
}