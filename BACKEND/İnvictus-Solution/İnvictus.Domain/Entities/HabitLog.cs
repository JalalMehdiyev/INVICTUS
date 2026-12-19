using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Domain.Entities
{
    public class HabitLog : Base
    {
        public DateTime Date { get; set; }
        public bool IsCompleted { get; set; }

        // Foreign Key
        public int HabitId { get; set; }
        public Habit Habit { get; set; }
    }
}
