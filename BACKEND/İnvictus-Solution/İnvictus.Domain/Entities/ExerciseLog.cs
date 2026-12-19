using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Domain.Entities
{
    public class ExerciseLog : Base
    {
        public string ExerciseName { get; set; }
        public string MuscleGroup { get; set; }  
        public double Weight { get; set; } 
        public int Reps { get; set; }
        public int Sets { get; set; }
        public DateTime Date { get; set; } 

        // Foreign Key
        public int UserId { get; set; }
    }
}
