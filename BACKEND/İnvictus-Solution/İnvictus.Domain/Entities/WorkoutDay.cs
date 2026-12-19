using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Domain.Entities
{
    public class WorkoutDay : Base
    {
        public int DayNumber { get; set; }       // 1, 2, 3...
        public string MuscleGroup { get; set; }  // "Sinə və Arxa qol"

        // Foreign Key
        public int WorkoutPlanId { get; set; }
        public WorkoutPlan WorkoutPlan { get; set; }

        public ICollection<WorkoutExercise> Exercises { get; set; }

        public WorkoutDay()
        {
            Exercises = new HashSet<WorkoutExercise>();
        }
    }
}
