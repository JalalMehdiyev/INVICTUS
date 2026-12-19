using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Application.Abstractions.Services
{
    public interface IWeeklyReportService
    {
        Task SendWeeklyReportsAsync();
    }
}
