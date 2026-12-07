using CalorieTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CalorieTracker.Api.Data
{
    public class AppDbContext : DbContext
    {
        // Constructor with options parameter
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Food> Foods { get; set; }
        public DbSet<FoodLog> FoodLogs { get; set; }
        public DbSet<Goal> Goals { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<GroupMember> GroupMembers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Usernames and invite codes must be unique
            modelBuilder.Entity<User>().HasIndex(u => u.Name).IsUnique();
            modelBuilder.Entity<Group>().HasIndex(g => g.InviteCode).IsUnique();

            // A user can only join the same group once
            modelBuilder.Entity<GroupMember>()
                .HasIndex(gm => new { gm.GroupId, gm.UserId })
                .IsUnique();

            // SQL Server does not allow multiple cascade delete paths,
            // so these relationships do not cascade
            modelBuilder.Entity<Group>()
                .HasOne(g => g.Owner)
                .WithMany()
                .HasForeignKey(g => g.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<GroupMember>()
                .HasOne(gm => gm.User)
                .WithMany(u => u.GroupMemberships)
                .HasForeignKey(gm => gm.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FoodLog>()
                .HasOne(fl => fl.Food)
                .WithMany(f => f.FoodLogs)
                .HasForeignKey(fl => fl.FoodId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}