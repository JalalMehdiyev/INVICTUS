using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Domain.Entities
{
    public class Habit : Base
    {
        public string Name { get; set; }        // Məs: "3 Litr Su"
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int CurrentStreak { get; set; } = 0; 
        public int LongestStreak { get; set; } = 0;
        public bool IsDeleted { get; set; } = false;

        // Foreign Key
        public int UserId { get; set; }
        public User User { get; set; }

        public ICollection<HabitLog> HabitLogs { get; set; }

        public Habit()
        {
            HabitLogs = new HashSet<HabitLog>();
        }
    }
}
