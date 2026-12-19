using Invictus.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Domain.Entities
{
    public class WeightLog : Base
    {
        public double Weight { get; set; } // Kiloqramla çəki
        public DateTime Date { get; set; }

        // Foreign Key
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
