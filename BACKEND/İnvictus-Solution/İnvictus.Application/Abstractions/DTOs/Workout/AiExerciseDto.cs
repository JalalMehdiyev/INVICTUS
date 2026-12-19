using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Application.Abstractions.DTOs.Workout
{
    public class AiExerciseDto
    {
        public string ExerciseName { get; set; }
        public int Sets { get; set; }
        public string Reps { get; set; }
        public string Note { get; set; }
    }
}
