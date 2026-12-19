using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Application.Abstractions.DTOs.Statistics
{
    public class DashboardStatsDTO
    {
        public int WorkoutsThisMonth { get; set; }
        public int? DaysSinceLastWorkout { get; set; }
    }
}
