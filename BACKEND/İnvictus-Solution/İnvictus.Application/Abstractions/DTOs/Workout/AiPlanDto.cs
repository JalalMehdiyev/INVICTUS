using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Application.Abstractions.DTOs.Workout
{
    public class AiPlanDto
    {
        public string Name { get; set; }
        public string Difficulty { get; set; }
        public int DurationWeeks { get; set; }
        public List<AiDayDto> Days { get; set; } = new();
    }
}
