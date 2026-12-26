using Invictus.Application.Abstractions.Repositories.Generic;
using Invictus.Application.Abstractions.Services;
using Invictus.Domain.Entities;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Application.Implementations.Services
{
    public class WeeklyReportService : IWeeklyReportService
    {
        private readonly IGenericRepository<UserSetting> _settingsRepo;
        private readonly IGenericRepository<User> _userRepo;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;

        public WeeklyReportService(
            IGenericRepository<UserSetting> settingsRepo,
            IGenericRepository<User> userRepo,
            IEmailService emailService,
            IConfiguration configuration)
        {
            _settingsRepo = settingsRepo;
            _userRepo = userRepo;
            _emailService = emailService;
            _configuration = configuration;
        }

        public async Task SendWeeklyReportsAsync()
        {
            // Yalnız e-mail ayarı açıq olanları tapırıq
            var userSettings = (await _settingsRepo.FindAsync(s => s.EmailReports == true)).ToList();
            var userIds = userSettings.Select(s => s.UserId).Distinct().ToList();
            if (userIds.Count == 0) return;

            // Bütün uyğun istifadəçiləri tək SQL sorğusu ilə gətiririk (N+1 həlli)
            var usersById = (await _userRepo.FindAsync(u => userIds.Contains(u.Id)))
                .ToDictionary(u => u.Id);

            foreach (var userId in userIds)
            {
                if (!usersById.TryGetValue(userId, out var user) || string.IsNullOrEmpty(user.Email)) continue;

                string subject = "INVICTUS | Yeni Həftəyə Hazırsan? 🚀";
                string htmlBody = GenerateMotivationalTemplate(user.FullName ?? "Çempion");

                await _emailService.SendEmailAsync(user.Email, subject, htmlBody);
            }
        }

        private string GenerateMotivationalTemplate(string userName)
        {
            var safeUserName = WebUtility.HtmlEncode(userName);
            var frontendBaseUrl = (_configuration["FrontendSettings:BaseUrl"] ?? "https://invictus-nine-rho.vercel.app").TrimEnd('/');
            var dashboardUrl = $"{frontendBaseUrl}/dashboard.html";

            return $@"
            <div style='background-color: #000000; color: #ffffff; font-family: Arial, sans-serif; padding: 40px 20px; text-align: center;'>
                <h1 style='color: #f36100; font-weight: 900; letter-spacing: 2px;'>INVICTUS</h1>
                <h2 style='color: #ffffff;'>Salam, {safeUserName}!</h2>
                <p style='color: #a9a9a9; font-size: 16px; max-width: 500px; margin: 0 auto;'>
                    Yeni bir həftə, yeni bir başlanğıc deməkdir. Keçən həftə nə qədər məşq etməyindən asılı olmayaraq, 
                    sabahkı gün özünü sübut etmək üçün yeni bir şansdır. Hədəflərinə çatmaq üçün sadəcə başla və davamlı ol!
                </p>
                
                <div style='background-color: #151515; border: 1px solid #222; border-radius: 8px; padding: 20px; margin: 30px auto; max-width: 400px;'>
                    <h3 style='color: #f36100; margin-top: 0; font-style: italic;'>Həftənin Sözü</h3>
                    <p style='font-size: 18px; margin: 10px 0;'>""Bəhanələr kalori yandırmır.""</p>
                </div>

                <a href='{dashboardUrl}' style='display: inline-block; background-color: #f36100; color: #ffffff; text-decoration: none; padding: 12px 30px; font-weight: bold; border-radius: 4px; margin-top: 20px;'>
                    KEEP GOING
                </a>
            </div>";
        }
    }
}
