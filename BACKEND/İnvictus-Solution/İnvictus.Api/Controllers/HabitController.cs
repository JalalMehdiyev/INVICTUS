using Invictus.Application.Abstractions.DTOs.Habit;
using Invictus.Application.Abstractions.Repositories;
using Invictus.Application.Abstractions.Repositories.Generic;
using Invictus.Application.Abstractions.Services;
using Invictus.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Invictus.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class HabitsController : ControllerBase
    {
        private readonly IHabitService _habitService;
        private readonly IGenericRepository<HabitLog> _habitLogRepo;
        private readonly IGenericRepository<UserProfile> _profileRepo;
        private readonly IUnitOfWork _unitOfWork;

        // Constructor
        public HabitsController(IHabitService habitService,IGenericRepository<UserProfile> profileRepo, IUnitOfWork unitOfWork, IGenericRepository<HabitLog> habitLogRepo)
        {
            _habitService = habitService;
            _profileRepo = profileRepo;
            _unitOfWork = unitOfWork;
            _habitLogRepo = habitLogRepo;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateHabitDTO dto)
        {
            string userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            dto.UserId = int.Parse(userIdString);

            await _habitService.CreateAsync(dto);
            return Ok(new { message = "Vərdiş yaradıldı!" });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool includeAll = false)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdString))
                return Unauthorized("Sizin tokeninizdə ID tapılmadı.");

            int userId = int.Parse(userIdString);
            var habits = await _habitService.GetAllByUserIdAsync(userId, includeAll);
            return Ok(habits);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
                var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                int userId = int.Parse(userIdString);

                var userHabits = await _habitService.GetAllByUserIdAsync(userId);

                var habit = userHabits.FirstOrDefault(h => h.Id == id);

                if (habit == null)
                {
                    return NotFound(new { error = "Vərdiş tapılmadı." });
                }

                return Ok(habit);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
                var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                int userId = int.Parse(userIdString);

                var userHabits = await _habitService.GetAllByUserIdAsync(userId);

                if (!userHabits.Any(h => h.Id == id))
                {
                    return NotFound(new { error = "Vərdiş tapılmadı." });
                }

                await _habitService.DeleteAsync(id);
                return Ok(new { message = "Vərdiş silindi (passiv edildi)." });
            
        }
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateHabitDTO dto)
        {
                if (dto == null) return BadRequest("Məlumat göndərilməyib");

                var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                int userId = int.Parse(userIdString);

                var userHabits = await _habitService.GetAllByUserIdAsync(userId);

                if (!userHabits.Any(h => h.Id == dto.Id))
                {
                    return NotFound(new { error = "Vərdiş tapılmadı." });
                }

                await _habitService.UpdateAsync(dto);
                return Ok(new { message = "Vərdiş uğurla yeniləndi!" });

        }
        [HttpPost("log")]
        public async Task<IActionResult> ToggleLog([FromBody] HabitLogDTO dto)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int userId = int.Parse(userIdString);

            var userHabits = await _habitService.GetAllByUserIdAsync(userId);

            if (!userHabits.Any(h => h.Id == dto.HabitId))
            {
                return NotFound(new { error = "Vərdiş tapılmadı." });
            }

            // 1. Vərdişin statusunu dəyişirik (Sənin service-in bunu edir)
            await _habitService.ToggleLogAsync(dto);

            // 2. YENİ: Bugünkü log-u tapırıq ki, vəziyyəti bilək
            // Əgər sənin sistemində UTC vaxtıdırsa DateTime.UtcNow istifadə et.
            var today = DateTime.Today;
            var logs = await _habitLogRepo.FindAsync(l => l.HabitId == dto.HabitId && l.Date.Date == today);
            var currentLog = logs.FirstOrDefault();

            // 3. İstifadəçinin profilini tapıb XP-ni tənzimləyirik
            var profiles = await _profileRepo.FindAsync(p => p.UserId == userId);
            var profile = profiles.FirstOrDefault();

            string responseMessage = "Status dəyişdirildi!";

            if (profile != null && currentLog != null)
            {
                if (currentLog.IsCompleted)
                {
                    // Quş qoyuldu: +10 XP
                    profile.TotalXP += 10;
                    responseMessage = "+10 XP qazandınız! 🚀";
                }
                else
                {
                    // Quş götürüldü: -10 XP (geri alırıq)
                    profile.TotalXP -= 10;

                    // Xalın mənfiyə düşməməsi üçün kiçik qoruma (XP 0-dan aşağı ola bilməz)
                    if (profile.TotalXP < 0) profile.TotalXP = 0;

                    responseMessage = "10 XP geri alındı.";
                }

                _profileRepo.Update(profile);
                await _unitOfWork.SaveChangesAsync();
            }

            return Ok(new { message = responseMessage });
        }
    }
}
