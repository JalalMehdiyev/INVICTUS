using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Application.Abstractions.DTOs.Statistics
{
    public class AddExerciseLogDTO
    {
        public string ExerciseName { get; set; }
        public string MuscleGroup { get; set; }
        public double Weight { get; set; }
        public int Reps { get; set; }
        public int Sets { get; set; }
        public DateTime Date { get; set; }
    }
}
