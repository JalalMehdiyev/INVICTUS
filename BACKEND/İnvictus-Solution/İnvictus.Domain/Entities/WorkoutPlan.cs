using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Domain.Entities
{
    public class WorkoutPlan : Base
    {
        public string Name { get; set; }           // Məs: "30 Günlük Arıqlama"
        public string Difficulty { get; set; }     // Məs: "Beginner"
        public int DurationWeeks { get; set; }     // Məs: 4 həftə
        public bool IsCurrent { get; set; }        // Hazırkı plan budurmu?

        // Foreign Key
        public int UserId { get; set; }
        public User User { get; set; }

        public ICollection<WorkoutDay> WorkoutDays { get; set; }

        public WorkoutPlan()
        {
            WorkoutDays = new HashSet<WorkoutDay>();
        }
    }
}
