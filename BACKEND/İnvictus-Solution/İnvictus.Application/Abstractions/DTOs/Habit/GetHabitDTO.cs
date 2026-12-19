using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Application.Abstractions.DTOs.Habit
{
    public class GetHabitDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public bool IsCompletedToday { get; set; }
        public bool IsDeleted { get; set; }
        public int CurrentStreak { get; set; }
        public int LongestStreak { get; set; }
        public List<DateTime> History { get; set; }
    }
}
