using Darna.Models;
using Microsoft.EntityFrameworkCore;

namespace Darna.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Tenant> Tenants => Set<Tenant>();
        public DbSet<Property> Properties => Set<Property>();
        public DbSet<Contract> Contracts => Set<Contract>();
        public DbSet<Payment> Payments => Set<Payment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Montants en dinars : 3 chiffres après la virgule
            modelBuilder.Entity<Contract>().Property(c => c.MonthlyRent).HasPrecision(10, 3);
            modelBuilder.Entity<Contract>().Property(c => c.DepositAmount).HasPrecision(10, 3);
            modelBuilder.Entity<Payment>().Property(p => p.Amount).HasPrecision(10, 3);

            // Restrict : on ne supprime jamais des paiements par accident
            modelBuilder.Entity<Contract>().HasOne(c => c.Tenant).WithMany()
                .HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Contract>().HasOne(c => c.Property).WithMany()
                .HasForeignKey(c => c.PropertyId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Payment>().HasOne(p => p.Contract).WithMany()
                .HasForeignKey(p => p.ContractId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
