using System.Collections.Generic;

namespace InsuranceAgency.Models
{
    public class Agent
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public virtual User User { get; set; }
        public string AgentCode { get; set; }
        public decimal CommissionRate { get; set; }

        // Связи
        public virtual ICollection<InsuranceContract> Contracts { get; set; }
        public virtual ICollection<Report> Reports { get; set; }
    }
}