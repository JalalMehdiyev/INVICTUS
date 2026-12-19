using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Domain.Entities
{
    public class WorkoutExercise : Base
    {
        public string ExerciseName { get; set; } // "Bench Press"
        public int Sets { get; set; }            // 3
        public int Reps { get; set; }            // 12
        public string? Note { get; set; }        // "Asta endir"

        // Foreign Key
        public int WorkoutDayId { get; set; }
        public WorkoutDay WorkoutDay { get; set; }
    }
}
