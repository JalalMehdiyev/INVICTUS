using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Domain.Entities
{
    public class UserSetting : Base
    {
        // Sənin əvvəldən olan xassələrin
        public bool IsDarkMode { get; set; } = true; // Qara tema istifadə etdiyimiz üçün default true etdim
        public bool EnableNotifications { get; set; } = true;
        public string Language { get; set; } = "en"; // Default ingilis dili

        // HTML-dən gələn YENİ xassələr
        public string MeasurementUnit { get; set; } = "Metric";
        public bool EmailReports { get; set; } = true;
        public bool PublicProfile { get; set; } = true;
        public bool AiAnalysis { get; set; } = true;

        // Foreign Key
        public int UserId { get; set; }
        public User User { get; set; } // (Əgər Identity istifadə edirsənsə AppUser ola bilər, öz koduna uyğun saxla)
    }
}
