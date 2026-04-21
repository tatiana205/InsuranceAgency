using System.Collections.Generic;

namespace InsuranceAgency.Models
{
    public class InsuranceService
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal BaseRate { get; set; }
        public bool IsActive { get; set; } = true;
        public string Description { get; set; } = "";

        public virtual ICollection<InsuranceContract> Contracts { get; set; } = new List<InsuranceContract>();
    }
}