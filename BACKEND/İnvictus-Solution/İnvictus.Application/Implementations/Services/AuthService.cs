using Invictus.Application.Abstractions.DTOs.Auth;
using Invictus.Application.Abstractions.Repositories;
using Invictus.Application.Abstractions.Repositories.Generic;
using Invictus.Application.Abstractions.Services;
using Invictus.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Application.Implementations.Services
{
    public class AuthService : IAuthService
    {
        private readonly IGenericRepository<User> _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;

        public AuthService(IGenericRepository<User> userRepository, IUnitOfWork unitOfWork, IConfiguration configuration, IEmailService emailService)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            _emailService = emailService;
        }

        public async Task RegisterAsync(RegisterDTO dto)
        {
            if (dto.Password != dto.ConfirmPassword)
                throw new Exception("Şifrələr uyğun gəlmir!");

            var existingUser = await _userRepository.FindAsync(x => x.Email == dto.Email);
            if (existingUser.Any())
                throw new Exception("Bu email artıq qeydiyyatdan keçib!");

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = passwordHash,
                IsActive = true
            };

            await _userRepository.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();
        }
        public async Task<string> LoginAsync(LoginDTO dto)
        {
            var users = await _userRepository.FindAsync(x => x.Email == dto.Email);
            var user = users.FirstOrDefault();

            if (user == null)
                throw new Exception("Email və ya şifrə səhvdir!");

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);

            if (!isPasswordValid)
                throw new Exception("Email və ya şifrə səhvdir!");

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), 
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.FullName)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecretKey"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["JwtSettings:Issuer"],
                audience: _configuration["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        public async Task ForgotPasswordAsync(ForgotPasswordDTO dto)
        {
            // 1. Repository vasitəsilə istifadəçini tapırıq
            var users = await _userRepository.FindAsync(x => x.Email == dto.Email);
            var user = users.FirstOrDefault();

            if (user == null)
            {
                // Təhlükəsizlik qaydası: E-poçt tapılmasa belə xəta vermirik.
                return;
            }

            // 2. Təhlükəsiz Token yaradırıq
            var randomBytes = new byte[64];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }
            string resetToken = Convert.ToBase64String(randomBytes);

            // 3. Tokeni və bitmə vaxtını (1 saatlıq) entity-yə mənimsədirik
            user.PasswordResetToken = resetToken;
            user.ResetTokenExpires = DateTime.UtcNow.AddHours(1);

            // 4. Dəyişiklikləri UnitOfWork ilə yadda saxlayırıq
            await _unitOfWork.SaveChangesAsync();

            // 5. Reset linkini konfiqurasiyadan oxuyuruq (lokalda default Live Server)
            var frontendBaseUrl = (_configuration["FrontendSettings:BaseUrl"] ?? "http://127.0.0.1:5500/FRONTEND").TrimEnd('/');
            string resetLink = $"{frontendBaseUrl}/reset-password.html?token={Uri.EscapeDataString(resetToken)}&email={Uri.EscapeDataString(user.Email)}";

            string subject = "INVICTUS - Şifrə Sıfırlama";
            string emailBody = $@"
    <div style='font-family: Arial, sans-serif; background-color: #151515; padding: 40px; color: #ffffff; text-align: center;'>
        <h1 style='color: #f36100; letter-spacing: 2px;'>INVICTUS</h1>
        <h2>Salam!</h2>
        <p style='color: #a9a9a9; font-size: 16px;'>Hesabınızın şifrəsini sıfırlamaq üçün bir sorğu qəbul etdik.</p>
        <p style='color: #a9a9a9; font-size: 16px;'>Şifrənizi yeniləmək üçün aşağıdakı düyməyə klikləyin:</p>
        <br>
        <a href='{resetLink}' style='background-color: #f36100; color: #ffffff; padding: 15px 30px; text-decoration: none; font-weight: bold; font-size: 16px; border-radius: 2px; display: inline-block;'>ŞİFRƏNİ SIFIRLA</a>
        <br><br>
        <p style='color: #777; font-size: 12px;'>Əgər bu sorğunu siz etməmisinizsə, zəhmət olmasa bu mesaja məhəl qoymayın.</p>
    </div>";

            // Məktubu göndəririk
            await _emailService.SendEmailAsync(user.Email, subject, emailBody);
        }

        public async Task ResetPasswordAsync(ResetPasswordDTO dto)
        {
            // 1. İstifadəçini tapırıq
            var users = await _userRepository.FindAsync(x => x.Email == dto.Email);
            var user = users.FirstOrDefault();

            // 2. Təhlükəsizlik yoxlamaları (sabit vaxtlı müqayisə)
            bool isTokenValid = false;
            if (!string.IsNullOrEmpty(user?.PasswordResetToken) && !string.IsNullOrEmpty(dto.Token))
            {
                var storedBytes = Encoding.UTF8.GetBytes(user.PasswordResetToken);
                var providedBytes = Encoding.UTF8.GetBytes(dto.Token);
                isTokenValid = storedBytes.Length == providedBytes.Length &&
                               CryptographicOperations.FixedTimeEquals(storedBytes, providedBytes);
            }

            if (user == null || !isTokenValid || user.ResetTokenExpires < DateTime.UtcNow)
            {
                throw new Exception("Şifrə sıfırlama kodu yanlışdır və ya vaxtı keçib.");
            }

            // 3. YENİ ŞİFRƏNİ SƏNİN SİSTEMİNLƏ (BCrypt) HASH-LƏYİRİK
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

            // 4. İstifadədən sonra tokenləri sıfırlayırıq (təhlükəsizlik üçün)
            user.PasswordResetToken = null;
            user.ResetTokenExpires = null;

            // 5. Dəyişiklikləri yadda saxlayırıq
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
