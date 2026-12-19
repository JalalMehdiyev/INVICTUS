using Invictus.Application.Abstractions.DTOs.Workout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Application.Abstractions.Services
{
    public interface IGeminiService
    {
        Task<AiPlanDto> ConvertPlanTextToJsonAsync(string planText);
    }
}
