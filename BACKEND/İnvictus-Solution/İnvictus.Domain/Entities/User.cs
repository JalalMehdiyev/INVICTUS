using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Domain.Entities
{
    public class User: Base
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public bool IsActive { get; set; } = true;

        // Şifrə sıfırlamaq üçün
        public string? PasswordResetToken { get; set; }
        public DateTime? ResetTokenExpires { get; set; }

        // 1-to-1 Əlaqələr
        public UserProfile UserProfile { get; set; }
        public UserSetting UserSetting { get; set; }

        // 1-to-Many Əlaqələr
        public ICollection<Habit> Habits { get; set; }
        public ICollection<WorkoutPlan> WorkoutPlans { get; set; }

        // Listləri boş yaratmamaq üçün Constructor
        public User()
        {
            Habits = new HashSet<Habit>();
            WorkoutPlans = new HashSet<WorkoutPlan>();
        }
    }
}
