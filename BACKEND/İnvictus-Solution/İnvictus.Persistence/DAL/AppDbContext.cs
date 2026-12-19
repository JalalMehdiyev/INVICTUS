using Invictus.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Persistence.DAL
{
    public class AppDbContext : DbContext

    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<UserSetting> UserSettings { get; set; }
        public DbSet<Habit> Habits { get; set; }
        public DbSet<HabitLog> HabitLogs { get; set; }
        public DbSet<WorkoutPlan> WorkoutPlans { get; set; }
        public DbSet<WorkoutDay> WorkoutDays { get; set; }
        public DbSet<WorkoutExercise> WorkoutExercises { get; set; }
        public DbSet<WeightLog> WeightLogs { get; set; }
        public DbSet<WorkoutLog> WorkoutLogs { get; set; }
        public DbSet<ExerciseLog> ExerciseLogs { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // Bu sətir həmişə ən üstdə qalmalıdır!

            // WorkoutLog üçün kaskad silinməni (Cascade Delete) ləğv edirik
            modelBuilder.Entity<WorkoutLog>()
                .HasOne(w => w.WorkoutDay)
                .WithMany()
                .HasForeignKey(w => w.WorkoutDayId)
                .OnDelete(DeleteBehavior.Restrict); // XƏTANIN HƏLLİ BUDUR

            modelBuilder.Entity<WorkoutLog>()
                .HasOne(w => w.User)
                .WithMany()
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
