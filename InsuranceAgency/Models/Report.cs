using System;

namespace InsuranceAgency.Models
{
    public class Report
    {
        public int Id { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string ReportType { get; set; }
        public string Data { get; set; } 
        public int AgentId { get; set; }
        public virtual Agent Agent { get; set; }
    }
}