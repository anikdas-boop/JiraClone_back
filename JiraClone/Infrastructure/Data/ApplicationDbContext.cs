using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using JiraClone.Domain.Entities;

namespace JiraClone.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<AppUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }


        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<TicketType> TicketTypes { get; set; }
        public DbSet<TicketStatus> TicketStatuses { get; set; }
        public DbSet<TodoItem> TodoItems { get; set; }
        public DbSet<Comment> Comments { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // 1. Ignore the Identity tables you don't need
            builder.Ignore<IdentityUserLogin<string>>();
            builder.Ignore<IdentityUserToken<string>>();
            builder.Ignore<IdentityUserClaim<string>>();
            builder.Ignore<IdentityRoleClaim<string>>();

            // 2. Rename the remaining tables for a cleaner database schema
            builder.Entity<AppUser>().ToTable("Users");
            builder.Entity<IdentityRole>().ToTable("Roles");
            builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles");



            // --- CRITICAL CONFIGURATION: Prevent Multiple Cascade Paths ---
            builder.Entity<Ticket>()
                .HasOne(t => t.CreatedByUser)
                .WithMany()
                .HasForeignKey(t => t.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict); // If user is deleted, don't auto-delete ticket

            builder.Entity<Ticket>()
                .HasOne(t => t.AssignedToUser)
                .WithMany()
                .HasForeignKey(t => t.AssignedToUserId)
                .OnDelete(DeleteBehavior.SetNull); // If user is deleted, set assignee to null
            // --------------------------------------------------------------

            // Seed Lookup Data
            builder.Entity<TicketType>().HasData(
                new TicketType { Id = 1, Name = "Task" },
                new TicketType { Id = 2, Name = "Bug" },
                new TicketType { Id = 3, Name = "Feature" }
            );

            builder.Entity<TicketStatus>().HasData(
                new TicketStatus { Id = 1, Name = "To Do" },
                new TicketStatus { Id = 2, Name = "In Progress" },
                new TicketStatus { Id = 3, Name = "Done" }
            );

            builder.Entity<Comment>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
