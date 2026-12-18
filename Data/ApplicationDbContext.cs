using Darna.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Darna.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Report> Reports { get; set; }
        public DbSet<Property> Properties { get; set; }   // créé par la Personne 2
        // Les autres DbSet (Reservations, Payments...) seront ajoutés par les autres membres
    }
}
