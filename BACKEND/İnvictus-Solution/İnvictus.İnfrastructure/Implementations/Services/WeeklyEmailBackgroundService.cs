using Invictus.Application.Abstractions.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Infrastructure.Implementations.Services
{
    public class WeeklyEmailBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<WeeklyEmailBackgroundService> _logger;

        public WeeklyEmailBackgroundService(IServiceProvider serviceProvider, ILogger<WeeklyEmailBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                // Növbəti Bazar günü saat 20:00-a qədər olan vaxtı hesablayırıq
                TimeSpan delay = CalculateDelayUntilNextSunday8PM();

                _logger.LogInformation($"Növbəti e-maillər bu qədər vaxt sonra göndəriləcək: {delay.Days} gün, {delay.Hours} saat, {delay.Minutes} dəqiqə.");

                // Həmin vaxta qədər sistemi "yatızdırırıq"
                await Task.Delay(delay, stoppingToken);

                // Vaxt tamam olduqda e-mailləri göndəririk
                _logger.LogInformation("Motivasiya e-mailləri göndərilir...");
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var reportService = scope.ServiceProvider.GetRequiredService<IWeeklyReportService>();
                        await reportService.SendWeeklyReportsAsync();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "E-mail göndərilərkən XƏTA baş verdi.");
                }
            }
        }

        // Hesablama məntiqi
        private TimeSpan CalculateDelayUntilNextSunday8PM()
        {
            var now = DateTime.Now;

            // Bazar gününü (Sunday) tapırıq
            int daysUntilSunday = ((int)DayOfWeek.Sunday - (int)now.DayOfWeek + 7) % 7;

            // Əgər bu gün bazar günüdürsə və saat 20:00-ı keçibsə, NÖVBƏTİ bazar gününü hədəfləyirik
            if (daysUntilSunday == 0 && now.Hour >= 20)
            {
                daysUntilSunday = 7;
            }

            var nextSunday = now.Date.AddDays(daysUntilSunday);
            var targetTime = nextSunday.AddHours(20); // Saat 20:00

            return targetTime - now;
        }
    }
}
