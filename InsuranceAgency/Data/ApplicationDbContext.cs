using Microsoft.EntityFrameworkCore;
using InsuranceAgency.Models;

namespace InsuranceAgency.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<InsuranceService> InsuranceServices { get; set; }
        public DbSet<InsuranceContract> InsuranceContracts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Client>().ToTable("Clients");
            modelBuilder.Entity<InsuranceService>().ToTable("InsuranceServices");
            modelBuilder.Entity<InsuranceContract>().ToTable("InsuranceContracts");
        }
    }
}