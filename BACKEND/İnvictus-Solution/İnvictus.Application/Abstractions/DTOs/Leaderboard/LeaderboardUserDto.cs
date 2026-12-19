using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Application.Abstractions.DTOs.Leaderboard
{
    public class LeaderboardUserDto
    {
        public int Rank { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string ProfileImageUrl { get; set; }
        public string Location { get; set; }
        public int TotalXP { get; set; }
        public int StreakDays { get; set; }
    }
}
