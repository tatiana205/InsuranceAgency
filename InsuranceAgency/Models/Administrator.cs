namespace InsuranceAgency.Models
{
    public class Administrator
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public virtual User User { get; set; }
        public string Position { get; set; }
    }
}