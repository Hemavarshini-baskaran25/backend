using AI_Ticketing_System.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace AI_Ticketing_System.Infrastructure.Data
{
    public class AIAppDbContext : DbContext
    {
        public AIAppDbContext(DbContextOptions<AIAppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Engineer> Engineers { get; set; } = null!;
        public DbSet<Ticket> Tickets { get; set; } = null!;

        public DbSet<Admin> Admins { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Optional: Configure relationships
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.AssignedEmployee)
                .WithMany(e => e.AssignedTickets)
                .HasForeignKey(t => t.AssignedEmployeeId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }

    }
}