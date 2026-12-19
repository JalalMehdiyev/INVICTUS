using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Domain.Entities
{
    public class UserProfile : Base
    {
        // Şəxsi məlumatlar
        public string FullName { get; set; }
        public string? EmailAddress { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Location { get; set; }

        // Bədən göstəriciləri
        public double? Weight { get; set; }
        public double? Height { get; set; }
        public int? Age { get; set; }

        // Profil şəkli və Oyunlaşdırma (Gamification)
        public string? ProfileImageUrl { get; set; }
        public int TotalXP { get; set; } = 0;
        public int StreakDays { get; set; } = 0;

        // Foreign Key
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
