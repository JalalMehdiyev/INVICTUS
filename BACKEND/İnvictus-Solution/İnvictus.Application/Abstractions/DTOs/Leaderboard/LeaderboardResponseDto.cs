using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Application.Abstractions.DTOs.Leaderboard
{
    public class LeaderboardResponseDto
    {
        public List<LeaderboardUserDto> TopUsers { get; set; } // İlk 5 nəfər
        public LeaderboardUserDto CurrentUser { get; set; }    // Sənin öz mövqeyin
    }
}
