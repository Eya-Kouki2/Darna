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

        // ---- Personne 3 : Reservations & Contracts ----
        public DbSet<Reservation> Reservations => Set<Reservation>();
        public DbSet<Contract> Contracts => Set<Contract>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---- Personne 3 : Reservations & Contracts ----
            modelBuilder.Entity<Reservation>(e =>
            {
                e.Property(r => r.MonthlyRent).HasPrecision(18, 2);
                e.Property(r => r.Deposit).HasPrecision(18, 2);
                e.Property(r => r.TotalAmount).HasPrecision(18, 2);
                e.Property(r => r.Message).HasMaxLength(1000);
                e.Property(r => r.ResponseReason).HasMaxLength(500);

                e.HasOne(r => r.Property).WithMany(p => p.Reservations)
                    .HasForeignKey(r => r.PropertyId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(r => r.Tenant).WithMany()
                    .HasForeignKey(r => r.TenantId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(r => new { r.PropertyId, r.StartDate, r.EndDate });
            });

            modelBuilder.Entity<Contract>(e =>
            {
                e.Property(c => c.MonthlyRent).HasPrecision(18, 2);
                e.Property(c => c.Deposit).HasPrecision(18, 2);
                e.Property(c => c.ContractNumber).HasMaxLength(40);

                e.HasOne(c => c.Reservation).WithOne(r => r.Contract)
                    .HasForeignKey<Contract>(c => c.ReservationId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(c => c.ReservationId).IsUnique();
                e.HasIndex(c => c.ContractNumber).IsUnique();
            });
        }
    }
}