using System;

namespace InsuranceAgency.Models
{
    public class InsuranceContract
    {
        public int Id { get; set; }
        public string ContractNumber { get; set; } = "";
        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime EndDate { get; set; } = DateTime.Now.AddYears(1);
        public decimal InsuranceSum { get; set; }
        public decimal Premium { get; set; }
        public string Status { get; set; } = "Активен";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int ClientId { get; set; }
        public int ServiceId { get; set; }

        public virtual Client Client { get; set; } = null!;
        public virtual InsuranceService Service { get; set; } = null!;
    }
}