using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Application.Abstractions.DTOs.Habit
{
    public class CreateHabitDTO
    {
        public string Name { get; set; } 
        public int UserId { get; set; }
    }
}
