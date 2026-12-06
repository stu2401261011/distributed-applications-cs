using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

using Microsoft.EntityFrameworkCore;
using FitnessManagementSystem.Models;

namespace FitnessManagementSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Database tables

        public DbSet<Athlete> Athletes { get; set; }

        public DbSet<Coach> Coaches { get; set; }

        public DbSet<Belt> Belts { get; set; }

        public DbSet<TrainingSession> TrainingSessions { get; set; }

        public DbSet<Competition> Competitions { get; set; }

        public DbSet<CompetitionResult> CompetitionResults { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Athlete - Belt (Many-to-One)
            modelBuilder.Entity<Athlete>()
                .HasOne(a => a.Belt)
                .WithMany(b => b.Athletes)
                .HasForeignKey(a => a.BeltId)
                .OnDelete(DeleteBehavior.Restrict);

            // TrainingSession - Coach (Many-to-One)
            modelBuilder.Entity<TrainingSession>()
                .HasOne(t => t.Coach)
                .WithMany(c => c.TrainingSessions)
                .HasForeignKey(t => t.CoachId)
                .OnDelete(DeleteBehavior.Restrict);

            // CompetitionResult - Athlete
            modelBuilder.Entity<CompetitionResult>()
                .HasOne(r => r.Athlete)
                .WithMany()
                .HasForeignKey(r => r.AthleteId)
                .OnDelete(DeleteBehavior.Restrict);

            // CompetitionResult - Competition
            modelBuilder.Entity<CompetitionResult>()
                .HasOne(r => r.Competition)
                .WithMany(c => c.Results)
                .HasForeignKey(r => r.CompetitionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Prevent duplicate results for the same athlete
            // in the same competition
            modelBuilder.Entity<CompetitionResult>()
                .HasIndex(r => new
                {
                    r.AthleteId,
                    r.CompetitionId
                })
                .IsUnique();
        }
    }
}
