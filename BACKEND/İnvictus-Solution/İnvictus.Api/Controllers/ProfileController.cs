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
        private readonly ILogger<ProfileController> _logger;

        public ProfileController(
            IGenericRepository<UserProfile> profileRepo,
            IUnitOfWork unitOfWork,
            IGenericRepository<User> user,
            IWebHostEnvironment env,
            ILogger<ProfileController> logger)
        {
            _profileRepo = profileRepo;
            _unitOfWork = unitOfWork;
            _user = user;
            _env = env;
            _logger = logger;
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

            const long maxFileSize = 5 * 1024 * 1024; // 5 MB limit
            if (file.Length > maxFileSize)
                return BadRequest("Şəkil ölçüsü maksimum 5 MB ola bilər.");

            // 1. Yalnız şəkil fayllarına icazə verək (Təhlükəsizlik üçün)
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(fileExtension))
                return BadRequest("Yalnız JPG və ya PNG formatında şəkillər yükləyə bilərsiniz.");

            // Real fayl başlığı (magic bytes) yoxlaması
            using (var headerStream = file.OpenReadStream())
            {
                var header = new byte[8];
                int bytesRead = await headerStream.ReadAsync(header, 0, header.Length);
                bool isJpeg = (fileExtension == ".jpg" || fileExtension == ".jpeg") &&
                              bytesRead >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
                bool isPng = fileExtension == ".png" &&
                             bytesRead >= 8 && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E &&
                             header[3] == 0x47 && header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A;

                if (!isJpeg && !isPng)
                    return BadRequest("Yüklənən fayl etibarlı JPG və ya PNG şəkli deyil.");
            }

            try
            {
                // 2. Faylın adını unikal edirik ki, köhnə şəkillərlə qarışmasın (Məsələn: guid.jpg)
                var uniqueFileName = Guid.NewGuid().ToString() + fileExtension;

                // 3. Yadda saxlanacaq tam yol (wwwroot/uploads/...)
                var webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
                var uploadsFolder = Path.Combine(webRoot, "uploads");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                // 4. Faylı serverə fiziki olaraq yazırıq
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // 5. Bazada istifadəçinin profil şəklini yeniləyirik
                var relativePath = $"/uploads/{uniqueFileName}";

                var profiles = await _profileRepo.FindAsync(p => p.UserId == userId);
                var profile = profiles.FirstOrDefault();
                string? oldImageUrl = null;

                if (profile == null)
                {
                    profile = new UserProfile { UserId = userId, ProfileImageUrl = relativePath };
                    await _profileRepo.AddAsync(profile);
                }
                else
                {
                    oldImageUrl = profile.ProfileImageUrl;
                    profile.ProfileImageUrl = relativePath;
                    _profileRepo.Update(profile);
                }

                await _unitOfWork.SaveChangesAsync();

                // Köhnə şəkli yalnız yeni fayl uğurla saxlanandan sonra silirik
                if (!string.IsNullOrEmpty(oldImageUrl) && oldImageUrl.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        var oldFilePath = Path.Combine(uploadsFolder, Path.GetFileName(oldImageUrl));
                        if (System.IO.File.Exists(oldFilePath))
                            System.IO.File.Delete(oldFilePath);
                    }
                    catch (Exception deleteEx)
                    {
                        _logger.LogWarning(deleteEx, "Could not delete old profile image {OldImageUrl}.", oldImageUrl);
                    }
                }

                return Ok(new { imageUrl = relativePath });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UploadPhoto failed for user {UserId}.", userId);
                return StatusCode(500, "Şəkil yüklənərkən xəta baş verdi.");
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
