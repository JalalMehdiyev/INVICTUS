using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Application.Abstractions.DTOs.Workout
{
    public class AiDayDto
    { 
        public int Id { get; set; }
        public int DayNumber { get; set; }
        public string MuscleGroup { get; set; }
        public List<AiExerciseDto> Exercises { get; set; } = new();
    }
}
