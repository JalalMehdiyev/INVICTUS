using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Application.Abstractions.DTOs.Statistics
{
    public class AddWorkoutLogDTO
    {
        public int WorkoutDayId { get; set; }
        public DateTime Date { get; set; }
        public int DurationMinutes { get; set; }
        public double CaloriesBurned { get; set; }
    }
}
