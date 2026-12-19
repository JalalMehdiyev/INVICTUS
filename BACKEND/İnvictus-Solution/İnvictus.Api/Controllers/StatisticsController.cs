using Invictus.Application.Abstractions.DTOs.Statistics;
using Invictus.Application.Abstractions.Repositories;
using Invictus.Application.Abstractions.Repositories.Generic;
using Invictus.Application.Abstractions.Services;
using Invictus.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Invictus.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StatisticsController : ControllerBase
    {
        private readonly IStatisticsService _statisticsService;
        private readonly IGenericRepository<UserProfile> _profileRepo;
        private readonly IUnitOfWork _unitOfWork;

        public StatisticsController(IStatisticsService statisticsService, IGenericRepository<UserProfile> profileRepo, IUnitOfWork unitOfWork)
        {
            _statisticsService = statisticsService;
            _profileRepo = profileRepo;
            _unitOfWork = unitOfWork;
        }

        private int GetUserId()
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdString);
        }

        // --- ÇƏKİ (WEIGHT) ENDPOINT-LƏRİ ---

        [HttpPost("weight")]
        public async Task<IActionResult> AddWeight([FromBody] AddWeightLogDTO dto)
        {
            if (dto == null || dto.Weight <= 0)
                return BadRequest("Düzgün çəki daxil edin.");

            int userId = GetUserId();

            // 1. Çəkini bazaya qeyd edirik
            await _statisticsService.AddWeightLogAsync(userId, dto);

            // 2. YENİ: XP əlavə edirik
            var profiles = await _profileRepo.FindAsync(p => p.UserId == userId);
            var profile = profiles.FirstOrDefault();

            if (profile != null)
            {
                profile.TotalXP += 2; // Çəkini qeyd etdiyinə görə +2 XP

                _profileRepo.Update(profile);
                await _unitOfWork.SaveChangesAsync();
            }

            return Ok(new { message = "Çəki qeyd edildi və +2 XP qazandınız! ⚖️" });
        }

        [HttpGet("weight-history")]
        public async Task<IActionResult> GetWeightHistory([FromQuery] int months = 6)
        {
            int userId = GetUserId();
            var history = await _statisticsService.GetWeightHistoryAsync(userId, months);

            return Ok(history);
        }
        [HttpPost("workout")]
        public async Task<IActionResult> AddWorkoutLog([FromBody] AddWorkoutLogDTO dto)
        {
            if (dto == null || dto.WorkoutDayId <= 0)
                return BadRequest("Düzgün məlumat daxil edin.");

            int userId = GetUserId();

            // 1. Məşqi bitmiş olaraq qeyd edirik
            await _statisticsService.AddWorkoutLogAsync(userId, dto);

            // 2. YENİ: XP əlavə edirik
            var profiles = await _profileRepo.FindAsync(p => p.UserId == userId);
            var profile = profiles.FirstOrDefault();

            if (profile != null)
            {
                profile.TotalXP += 20; // Məşq gününü tam bitirdiyinə görə +20 XP

                _profileRepo.Update(profile);
                await _unitOfWork.SaveChangesAsync();
            }

            return Ok(new { message = "Məşq tamamlandı və +20 XP qazandınız! 🏆" });
        }

        [HttpGet("dashboard-stats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            int userId = GetUserId();
            var stats = await _statisticsService.GetDashboardStatsAsync(userId);

            return Ok(stats);
        }
        [HttpPost("exercise-log")]
        public async Task<IActionResult> AddExerciseLog([FromBody] AddExerciseLogDTO dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.ExerciseName))
                return BadRequest("Hərəkət adı mütləqdir.");

            int userId = GetUserId();

            // 1. Məşqi bazaya qeyd edirik (Sənin köhnə kodun)
            await _statisticsService.AddExerciseLogAsync(userId, dto);

            // 2. YENİ: İstifadəçinin profilini tapıb +5 XP veririk
            var profiles = await _profileRepo.FindAsync(p => p.UserId == userId);
            var profile = profiles.FirstOrDefault();

            if (profile != null)
            {
                profile.TotalXP += 5; // Hər hərəkət qeydi üçün +5 XP

                _profileRepo.Update(profile);
                await _unitOfWork.SaveChangesAsync();
            }

            return Ok(new { message = "Hərəkət qeydə alındı və +5 XP qazandınız! 💪" });
        }

        [HttpGet("strength-gains")]
        public async Task<IActionResult> GetStrengthGains([FromQuery] string exerciseName = "Bench Press", [FromQuery] int months = 6)
        {
            int userId = GetUserId();
            var data = await _statisticsService.GetStrengthGainsAsync(userId, exerciseName, months);

            return Ok(data);
        }

        [HttpGet("muscle-focus")]
        public async Task<IActionResult> GetMuscleFocus([FromQuery] int days = 30)
        {
            int userId = GetUserId();
            var data = await _statisticsService.GetMuscleFocusAsync(userId, days);

            return Ok(data);
        }
    }
}
