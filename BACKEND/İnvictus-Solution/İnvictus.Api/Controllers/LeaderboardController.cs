using Invictus.Application.Abstractions.DTOs.Leaderboard;
using Invictus.Application.Abstractions.Repositories.Generic;
using Invictus.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Invictus.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LeaderboardController : ControllerBase
    {
        private readonly IGenericRepository<UserProfile> _profileRepo;
        private readonly IGenericRepository<User> _userRepo;
        // 1. Settings repozitoriyasını bura əlavə edirik
        private readonly IGenericRepository<UserSetting> _settingsRepo;

        // Constructor-u yeniləyib settingsRepo-nu daxil edirik
        public LeaderboardController(
            IGenericRepository<UserProfile> profileRepo,
            IGenericRepository<User> userRepo,
            IGenericRepository<UserSetting> settingsRepo)
        {
            _profileRepo = profileRepo;
            _userRepo = userRepo;
            _settingsRepo = settingsRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetLeaderboard()
        {
            var currentUserIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(currentUserIdString, out int currentUserId)) return Unauthorized();

            // Bütün məlumatları çəkirik və sürətli axtarış (O(1)) üçün Dictionary-ə yığırıq
            var allUsers = await _userRepo.GetAllAsync();
            var profilesByUserId = (await _profileRepo.GetAllAsync())
                .GroupBy(p => p.UserId)
                .ToDictionary(g => g.Key, g => g.First());
            var settingsByUserId = (await _settingsRepo.GetAllAsync())
                .GroupBy(s => s.UserId)
                .ToDictionary(g => g.Key, g => g.First());

            // 2. Məlumatları birləşdiririk və FİLTRLƏYİRİK
            var leaderboard = allUsers
                .Where(u =>
                {
                    // Əgər ayar yoxdursa (default public) VƏ YA PublicProfile == true isə siyahıya salırıq
                    return !settingsByUserId.TryGetValue(u.Id, out var setting) || setting.PublicProfile == true;
                })
                .Select(u => {
                    profilesByUserId.TryGetValue(u.Id, out var profile);
                    return new LeaderboardUserDto
                    {
                        UserId = u.Id,
                        FullName = !string.IsNullOrEmpty(profile?.FullName) ? profile.FullName : u.FullName,
                        ProfileImageUrl = string.IsNullOrEmpty(profile?.ProfileImageUrl) ? "/assets/img/team/team-1.jpg" : profile.ProfileImageUrl,
                        Location = string.IsNullOrEmpty(profile?.Location) ? "Bilinmir" : profile.Location,
                        TotalXP = profile?.TotalXP ?? 0,
                        StreakDays = profile?.StreakDays ?? 0
                    };
                })
                // Əsas məntiq: Əvvəl XP-yə görə, sonra isə Streak-ə görə çoxdan aza sırala
                .OrderByDescending(x => x.TotalXP)
                .ThenByDescending(x => x.StreakDays)
                .ToList();

            // Sıraları (Rank) təyin edirik
            for (int i = 0; i < leaderboard.Count; i++)
            {
                leaderboard[i].Rank = i + 1;
            }

            // Backend-dən yalnız ilk 5 nəfəri və cari istifadəçini qaytarırıq
            var response = new LeaderboardResponseDto
            {
                TopUsers = leaderboard.Take(5).ToList(),
                CurrentUser = leaderboard.FirstOrDefault(u => u.UserId == currentUserId)
            };

            return Ok(response);
        }
    }
}
