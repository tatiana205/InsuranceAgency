using System.Collections.Generic;

namespace InsuranceAgency.Models
{
    public class Client
    {
        public int Id { get; set; }
        public string Type { get; set; } = "Физическое";
        public string NameOrFullName { get; set; } = "";
        public string INN { get; set; } = "";
        public string Address { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";

        public virtual ICollection<InsuranceContract> Contracts { get; set; } = new List<InsuranceContract>();
    }
}