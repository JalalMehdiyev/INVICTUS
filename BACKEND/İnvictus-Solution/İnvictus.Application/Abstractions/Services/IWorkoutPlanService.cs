using Invictus.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Application.Abstractions.Services
{
    public interface IWorkoutPlanService
    {
        Task<bool> SaveAiGeneratedPlanAsync(int userId, string planText);
        Task<WorkoutPlan> GetCurrentPlanAsync(int userId);
    }
}
