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
        private readonly IGenericRepository<WeightLog> _weightLogRepo;
        private readonly IGenericRepository<WorkoutLog> _workoutLogRepo;
        private readonly IGenericRepository<ExerciseLog> _exerciseLogRepo;
        private readonly IUnitOfWork _unitOfWork;

        private const int MaxDailyExerciseXpAwards = 10;

        public StatisticsController(
            IStatisticsService statisticsService,
            IGenericRepository<UserProfile> profileRepo,
            IGenericRepository<WeightLog> weightLogRepo,
            IGenericRepository<WorkoutLog> workoutLogRepo,
            IGenericRepository<ExerciseLog> exerciseLogRepo,
            IUnitOfWork unitOfWork)
        {
            _statisticsService = statisticsService;
            _profileRepo = profileRepo;
            _weightLogRepo = weightLogRepo;
            _workoutLogRepo = workoutLogRepo;
            _exerciseLogRepo = exerciseLogRepo;
            _unitOfWork = unitOfWork;
        }

        private static bool IsWithinXpDateWindow(DateTime date)
        {
            return Math.Abs((date.Date - DateTime.UtcNow.Date).TotalDays) <= 1;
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

            var targetDate = dto.Date.Date;
            bool canAwardXp = IsWithinXpDateWindow(targetDate) &&
                !(await _weightLogRepo.FindAsync(w => w.UserId == userId && w.Date.Date == targetDate)).Any();

            // 1. Çəkini bazaya qeyd edirik
            await _statisticsService.AddWeightLogAsync(userId, dto);

            // 2. Gündə maksimum 1 dəfə +2 XP veririk
            if (canAwardXp)
            {
                var profiles = await _profileRepo.FindAsync(p => p.UserId == userId);
                var profile = profiles.FirstOrDefault();

                if (profile != null)
                {
                    profile.TotalXP += 2;
                    _profileRepo.Update(profile);
                    await _unitOfWork.SaveChangesAsync();
                }

                return Ok(new { message = "Çəki qeyd edildi və +2 XP qazandınız! ⚖️" });
            }

            return Ok(new { message = "Çəki yeniləndi (bugünkü çəki XP limiti artıq alınıb)." });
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

            var targetDate = dto.Date.Date;
            bool canAwardXp = IsWithinXpDateWindow(targetDate) &&
                !(await _workoutLogRepo.FindAsync(w => w.UserId == userId && w.Date.Date == targetDate)).Any();

            // 1. Məşqi bitmiş olaraq qeyd edirik
            await _statisticsService.AddWorkoutLogAsync(userId, dto);

            // 2. Gündə maksimum 1 dəfə +20 XP veririk
            if (canAwardXp)
            {
                var profiles = await _profileRepo.FindAsync(p => p.UserId == userId);
                var profile = profiles.FirstOrDefault();

                if (profile != null)
                {
                    profile.TotalXP += 20;
                    _profileRepo.Update(profile);
                    await _unitOfWork.SaveChangesAsync();
                }

                return Ok(new { message = "Məşq tamamlandı və +20 XP qazandınız! 🏆" });
            }

            return Ok(new { message = "Məşq qeydə alındı (bugünkü məşq XP limiti artıq alınıb)." });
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

            var targetDate = dto.Date.Date;
            int todayExerciseCount = IsWithinXpDateWindow(targetDate)
                ? (await _exerciseLogRepo.FindAsync(e => e.UserId == userId && e.Date.Date == targetDate)).Count()
                : MaxDailyExerciseXpAwards;
            bool canAwardXp = todayExerciseCount < MaxDailyExerciseXpAwards;

            // 1. Hərəkəti bazaya qeyd edirik
            await _statisticsService.AddExerciseLogAsync(userId, dto);

            // 2. Gündə maksimum 10 hərəkət üçün +5 XP veririk (gündə maks. +50 XP)
            if (canAwardXp)
            {
                var profiles = await _profileRepo.FindAsync(p => p.UserId == userId);
                var profile = profiles.FirstOrDefault();

                if (profile != null)
                {
                    profile.TotalXP += 5;
                    _profileRepo.Update(profile);
                    await _unitOfWork.SaveChangesAsync();
                }

                return Ok(new { message = "Hərəkət qeydə alındı və +5 XP qazandınız! 💪" });
            }

            return Ok(new { message = "Hərəkət qeydə alındı (bugünkü hərəkət XP limiti dolub)." });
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
