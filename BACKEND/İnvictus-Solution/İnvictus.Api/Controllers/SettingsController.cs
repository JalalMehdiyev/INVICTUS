using Invictus.Application.Abstractions.DTOs.Settings;
using Invictus.Application.Abstractions.Repositories;
using Invictus.Application.Abstractions.Repositories.Generic;
using Invictus.Application.Abstractions.Services;
using Invictus.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Invictus.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SettingsController : ControllerBase
    {
        // Artıq UserSetting üçün repozitoriya istifadə edirik
        private readonly IGenericRepository<UserSetting> _settingsRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGenericRepository<User> _userRepo;

        public SettingsController(
            IGenericRepository<UserSetting> settingsRepo,
            IUnitOfWork unitOfWork,
            IGenericRepository<User> userRepo)
        {
            _settingsRepo = settingsRepo;
            _unitOfWork = unitOfWork;
            _userRepo = userRepo;
        }

        private int GetUserId()
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdString);
        }

        // 1. Mövcud ayarları gətirir (Yoxdursa yaradır)
        [HttpGet("get-settings")]
        public async Task<IActionResult> GetSettings()
        {
            int userId = GetUserId();
            var settingsList = await _settingsRepo.FindAsync(s => s.UserId == userId);
            var settings = settingsList.FirstOrDefault();

            // Əgər istifadəçinin ayarı hələ yoxdursa, default yaradaq
            if (settings == null)
            {
                settings = new UserSetting { UserId = userId };
                await _settingsRepo.AddAsync(settings);
                await _unitOfWork.SaveChangesAsync();
            }

            return Ok(new
            {
                settings.Language,
                settings.MeasurementUnit,
                settings.EmailReports,
                settings.PublicProfile,
                settings.AiAnalysis
            });
        }

        // 2. Ayarları yeniləyir
        [HttpPut("update-settings")]
        public async Task<IActionResult> UpdateSettings([FromBody] UpdateSettingsDto dto)
        {
            int userId = GetUserId();
            var settingsList = await _settingsRepo.FindAsync(s => s.UserId == userId);
            var settings = settingsList.FirstOrDefault();

            // YENİ: Əgər ayar yoxdursa xəta vermə, yenisini yarat (Upsert məntiqi)
            if (settings == null)
            {
                settings = new UserSetting { UserId = userId };
                await _settingsRepo.AddAsync(settings);
            }

            // Dəyərləri yenilə
            settings.Language = dto.Language;
            settings.MeasurementUnit = dto.MeasurementUnit;
            settings.EmailReports = dto.EmailReports;
            settings.PublicProfile = dto.PublicProfile;
            settings.AiAnalysis = dto.AiAnalysis;

            if (settings.Id > 0)
                _settingsRepo.Update(settings);

            await _unitOfWork.SaveChangesAsync();

            return Ok(new { message = "Ayarlar uğurla yadda saxlanıldı!" });
        }

        // 3. Hesabı Həmişəlik Silmək (Danger Zone)
        [HttpDelete("delete-account")]
        public async Task<IActionResult> DeleteAccount()
        {
            int userId = GetUserId(); // Artıq ID-ni birbaşa metodumuzla alırıq
            var users = await _userRepo.FindAsync(u => u.Id == userId);
            var user = users.FirstOrDefault();

            if (user == null) return NotFound("İstifadəçi tapılmadı");

            // İstifadəçini bazadan silirik
            _userRepo.Delete(user);
            await _unitOfWork.SaveChangesAsync();

            return Ok(new { message = "Hesabınız həmişəlik silindi." });
        }
    }
    
}
