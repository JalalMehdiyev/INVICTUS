using Invictus.Application.Abstractions.DTOs.Statistics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Application.Abstractions.Services
{
    public interface IStatisticsService
    {
        Task AddWeightLogAsync(int userId, AddWeightLogDTO dto);
        Task<List<WeightChartDTO>> GetWeightHistoryAsync(int userId, int months = 6);
        Task AddWorkoutLogAsync(int userId, AddWorkoutLogDTO dto);
        Task<DashboardStatsDTO> GetDashboardStatsAsync(int userId);
        Task AddExerciseLogAsync(int userId, AddExerciseLogDTO dto);
        Task<List<StrengthChartDTO>> GetStrengthGainsAsync(int userId, string exerciseName, int months = 6);
        Task<List<MuscleFocusDTO>> GetMuscleFocusAsync(int userId, int days = 30);
        Task<(int workoutsCompleted, double caloriesBurned, int exercisesDone)> GetWeeklyEmailStatsAsync(int userId);
    }
}
