using Microsoft.EntityFrameworkCore;
using PickDropVan.Models;

namespace PickDropVan.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Mechanic> Mechanics { get; set; }
        public DbSet<Garage> Garages { get; set; }
        public DbSet<CustomerProblem> CustomerProblems { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<ServiceRequest> ServiceRequests { get; set; }
        public DbSet<TowingRequest> TowingRequests { get; set; }
        public DbSet<ActiveService> ActiveServices { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.Problem)
                .WithMany(p => p.Notifications)
                .HasForeignKey(n => n.ProblemId)
                .OnDelete(DeleteBehavior.Cascade);

            // Create unique constraint on ProblemId and MechanicId
            modelBuilder.Entity<Notification>()
                .HasIndex(n => new { n.ProblemId, n.MechanicId })
                .IsUnique();
        }
    }
} 