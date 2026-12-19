using Invictus.Application.Abstractions.DTOs.Profile;
using Invictus.Application.Abstractions.Repositories;
using Invictus.Application.Abstractions.Repositories.Generic;
using Invictus.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Invictus.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly IGenericRepository<UserProfile> _profileRepo;
        private readonly IGenericRepository<User> _user;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _env;

        public ProfileController(IGenericRepository<UserProfile> profileRepo, IUnitOfWork unitOfWork, IGenericRepository<User> user,IWebHostEnvironment env)
        {
            _profileRepo = profileRepo;
            _unitOfWork = unitOfWork;
            _user = user;
            _env = env;
        }

        [HttpGet]
        public async Task<IActionResult> GetProfile()
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdString, out int userId)) return Unauthorized();

            // 1. Əsas qeydiyyatdan keçmiş User-i tapırıq
            var users = await _user.FindAsync(u => u.Id == userId);
            var mainUser = users.FirstOrDefault();

            if (mainUser == null) return NotFound("İstifadəçi tapılmadı");

            // 2. UserProfile-i tapırıq
            var profiles = await _profileRepo.FindAsync(p => p.UserId == userId);
            var profile = profiles.FirstOrDefault();

            // 3. Əgər profil hələ heç yaranmayıbsa, mainUser-dən məlumatları qaytarırıq
            if (profile == null)
            {
                return Ok(new ProfileDto
                {
                    FullName = mainUser.FullName, // Əgər sənin User modelində ad/soyad ayrıdırsa bura mainUser.FirstName + " " + mainUser.LastName yazarsan
                    EmailAddress = mainUser.Email, // User modelində email necə adlanırsa (məsələn Email) onu yaz
                    TotalXP = 0,
                    StreakDays = 0
                });
            }

            // 4. Əgər profil varsa, amma bəzi məlumatlar boşdursa (məsələn yeni yaranıb), yenə mainUser-dən kömək alırıq
            var result = new ProfileDto
            {
                FullName = !string.IsNullOrEmpty(profile.FullName) ? profile.FullName : mainUser.FullName,
                EmailAddress = !string.IsNullOrEmpty(profile.EmailAddress) ? profile.EmailAddress : mainUser.Email,
                PhoneNumber = profile.PhoneNumber,
                Location = profile.Location,
                Weight = profile.Weight,
                Height = profile.Height,
                Age = profile.Age,
                TotalXP = profile.TotalXP,
                StreakDays = profile.StreakDays,
                ProfileImageUrl = profile.ProfileImageUrl
            };

            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdString, out int userId)) return Unauthorized();

            var profiles = await _profileRepo.FindAsync(p => p.UserId == userId);
            var profile = profiles.FirstOrDefault();

            if (profile == null)
            {
                // Yenidir, yaradırıq
                profile = new UserProfile { UserId = userId };
                await _profileRepo.AddAsync(profile);
            }

            // Məlumatları mənimsədirik
            profile.FullName = dto.FullName;
            profile.EmailAddress = dto.EmailAddress;
            profile.PhoneNumber = dto.PhoneNumber;
            profile.Location = dto.Location;
            profile.Weight = dto.Weight;
            profile.Height = dto.Height;
            profile.Age = dto.Age;

            if (profile.Id > 0)
                _profileRepo.Update(profile);

            await _unitOfWork.SaveChangesAsync();
            return Ok(new { message = "Profil uğurla yeniləndi!" });
        }
        [HttpPost("upload-photo")]
        public async Task<IActionResult> UploadPhoto(IFormFile file)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdString, out int userId)) return Unauthorized();

            if (file == null || file.Length == 0)
                return BadRequest("Fayl seçilməyib.");

            // 1. Yalnız şəkil fayllarına icazə verək (Təhlükəsizlik üçün)
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
            var fileExtension = Path.GetExtension(file.FileName).ToLower();
            if (!allowedExtensions.Contains(fileExtension))
                return BadRequest("Yalnız JPG və ya PNG formatında şəkillər yükləyə bilərsiniz.");

            try
            {
                // 2. Faylın adını unikal edirik ki, köhnə şəkillərlə qarışmasın (Məsələn: guid-image.jpg)
                var uniqueFileName = Guid.NewGuid().ToString() + fileExtension;

                // 3. Yadda saxlanacaq tam yol (wwwroot/uploads/...)
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                // Əgər uploads qovluğu yoxdursa yaratsın (sığorta üçün)
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                // 4. Faylı serverə fiziki olaraq yazırıq
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // 5. Bazada istifadəçinin profil şəklini yeniləyirik
                // Brauzerin başa düşəcəyi relativ yol (Məsələn: /uploads/guid.jpg)
                var relativePath = $"/uploads/{uniqueFileName}";

                var profiles = await _profileRepo.FindAsync(p => p.UserId == userId);
                var profile = profiles.FirstOrDefault();

                if (profile == null)
                {
                    // Nadir halda profil yoxdursa yaradırıq
                    profile = new UserProfile { UserId = userId, ProfileImageUrl = relativePath };
                    await _profileRepo.AddAsync(profile);
                }
                else
                {
                    // Varsa köhnə şəkli silə də bilərik (yer tutmasın deyə), amma hələlik sadəcə yolunu dəyişək
                    profile.ProfileImageUrl = relativePath;
                    _profileRepo.Update(profile);
                }

                await _unitOfWork.SaveChangesAsync();

                // Frontend-ə yeni şəklin yolunu qaytarırıq ki, dərhal göstərsin
                return Ok(new { imageUrl = relativePath });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Şəkil yüklənərkən xəta: {ex.Message}");
            }
        }
        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdString, out int userId)) return Unauthorized();

            var users = await _user.FindAsync(u => u.Id == userId);
            var user = users.FirstOrDefault();

            if (user == null) return NotFound("İstifadəçi tapılmadı.");

            // 1. Köhnə şifrənin doğru olub-olmadığını BCrypt ilə yoxlayırıq
            // DİQQƏT: Sənin User modelində xassənin adı "PasswordHash" olduğu üçün onu istifadə edirik
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash);

            if (!isPasswordValid)
            {
                return BadRequest("Cari şifrə yanlışdır.");
            }

            // 2. Yeni şifrəni BCrypt ilə hash-ləyib modelə mənimsədirik
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

            _user.Update(user);
            await _unitOfWork.SaveChangesAsync();

            return Ok(new { message = "Şifrəniz uğurla yeniləndi!" });
        }
    }
}
