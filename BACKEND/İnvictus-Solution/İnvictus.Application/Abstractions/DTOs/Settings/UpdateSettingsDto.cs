using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Application.Abstractions.DTOs.Settings
{
    public class UpdateSettingsDto
    {
        public string MeasurementUnit { get; set; }
        public string Language { get; set; }
        public bool EmailReports { get; set; }
        public bool PublicProfile { get; set; }
        public bool AiAnalysis { get; set; }
    }
}
