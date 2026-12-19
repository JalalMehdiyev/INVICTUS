using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Domain.Entities
{
    public class WorkoutLog : Base
    {
        public DateTime Date { get; set; } 
        public int DurationMinutes { get; set; } 
        public double CaloriesBurned { get; set; }

        // Foreign Keys
        public int UserId { get; set; }
        public User User { get; set; }
        public int WorkoutDayId { get; set; }
        public WorkoutDay WorkoutDay { get; set; }
    }
}
