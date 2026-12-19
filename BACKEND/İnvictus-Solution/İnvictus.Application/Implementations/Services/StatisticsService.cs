using Invictus.Application.Abstractions.DTOs.Statistics;
using Invictus.Application.Abstractions.Repositories;
using Invictus.Application.Abstractions.Repositories.Generic;
using Invictus.Application.Abstractions.Services;
using Invictus.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Application.Implementations.Services
{
    public class StatisticsService : IStatisticsService
    {
        private readonly IGenericRepository<WeightLog> _weightLogRepository;
        private readonly IGenericRepository<WorkoutLog> _workoutLogRepository;
        private readonly IGenericRepository<ExerciseLog> _exerciseLogRepository;
        private readonly IUnitOfWork _unitOfWork;

        public StatisticsService(IGenericRepository<WeightLog> weightLogRepository, IUnitOfWork unitOfWork, IGenericRepository<WorkoutLog> workoutLogRepository, IGenericRepository<ExerciseLog> exerciseLogRepository)
        {
            _weightLogRepository = weightLogRepository;
            _unitOfWork = unitOfWork;
            _workoutLogRepository = workoutLogRepository;
            _exerciseLogRepository = exerciseLogRepository;
        }

        public async Task AddWeightLogAsync(int userId, AddWeightLogDTO dto)
        {
            // Eyni gündə iki dəfə çəki girsə, əvvəlcə yoxlayırıq
            var existingLogs = await _weightLogRepository.FindAsync(w => w.UserId == userId && w.Date.Date == dto.Date.Date);
            var existingLog = existingLogs.FirstOrDefault();

            if (existingLog != null)
            {
                // Əgər bu gün üçün artıq çəki yazılıbsa, sadəcə yeniləyirik
                existingLog.Weight = dto.Weight;
                _weightLogRepository.Update(existingLog);
            }
            else
            {
                // Yoxdursa, yeni qeyd yaradırıq (Sadəcə olan xüsusiyyətlərlə)
                var newLog = new WeightLog
                {
                    UserId = userId,
                    Weight = dto.Weight,
                    Date = dto.Date
                };
                await _weightLogRepository.AddAsync(newLog);
            }

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<WeightChartDTO>> GetWeightHistoryAsync(int userId, int months = 6)
        {
            var startDate = DateTime.UtcNow.AddMonths(-months);

            // IsDeleted şərtini sildik, çünki Base-də yoxdur
            var logs = await _weightLogRepository.FindAsync(w => w.UserId == userId && w.Date >= startDate);

            // Qrafik üçün tarixlərə görə sıraya düzürük
            var chartData = logs
                .OrderBy(w => w.Date)
                .Select(w => new WeightChartDTO
                {
                    DateLabel = w.Date.ToString("dd MMM"), // Məsələn: "21 Fev"
                    Weight = w.Weight
                })
                .ToList();

            return chartData;
        }
        public async Task AddWorkoutLogAsync(int userId, AddWorkoutLogDTO dto)
        {
            var newLog = new WorkoutLog
            {
                UserId = userId,
                WorkoutDayId = dto.WorkoutDayId,
                Date = dto.Date,
                DurationMinutes = dto.DurationMinutes,
                CaloriesBurned = dto.CaloriesBurned
            };

            await _workoutLogRepository.AddAsync(newLog);
            await _unitOfWork.SaveChangesAsync();
        }

        // YENİ: Dashboard üçün ümumi statistikanı gətirmək
        public async Task<DashboardStatsDTO> GetDashboardStatsAsync(int userId)
        {
            var logs = await _workoutLogRepository.FindAsync(w => w.UserId == userId);

            var today = DateTime.Now.Date;
            var firstDayOfMonth = new DateTime(today.Year, today.Month, 1);

            // 1. Bu ay edilən məşqlərin sayı
            int workoutsThisMonth = logs.Count(w => w.Date.Date >= firstDayOfMonth);

            // 2. Son məşqdən neçə gün keçib
            int? daysSinceLast = null;
            if (logs.Any())
            {
                var lastWorkoutDate = logs.Max(w => w.Date.Date);
                daysSinceLast = (today - lastWorkoutDate).Days;

                // Əgər saat fərqinə görə mənfi rəqəm alınarsa, 0 edirik (yəni bu gün)
                if (daysSinceLast < 0) daysSinceLast = 0;
            }

            return new DashboardStatsDTO
            {
                WorkoutsThisMonth = workoutsThisMonth,
                DaysSinceLastWorkout = daysSinceLast
            };
        }
        public async Task AddExerciseLogAsync(int userId, AddExerciseLogDTO dto)
        {
            var newLog = new ExerciseLog
            {
                UserId = userId,
                ExerciseName = dto.ExerciseName,
                MuscleGroup = dto.MuscleGroup,
                Weight = dto.Weight,
                Reps = dto.Reps,
                Date = dto.Date
            };

            await _exerciseLogRepository.AddAsync(newLog);
            await _unitOfWork.SaveChangesAsync();
        }

        // Güc Artımı (Seçilmiş hərəkətə görə zamanla qaldırılan MAX çəkini verir)
        public async Task<List<StrengthChartDTO>> GetStrengthGainsAsync(int userId, string exerciseName, int months = 6)
        {
            var startDate = DateTime.UtcNow.AddMonths(-months);

            // Yalnız bu istifadəçinin və seçilmiş hərəkətin məlumatlarını gətiririk
            var logs = await _exerciseLogRepository.FindAsync(e =>
                e.UserId == userId &&
                e.ExerciseName.ToLower() == exerciseName.ToLower() &&
                e.Date >= startDate);

            // Eyni gündə bir neçə set edibsə, ən ağır (MaxWeight) olanı seçirik ki, qrafik düzgün çıxsın
            var chartData = logs
                .GroupBy(e => e.Date.Date)
                .OrderBy(g => g.Key)
                .Select(g => new StrengthChartDTO
                {
                    DateLabel = g.Key.ToString("dd MMM"),
                    MaxWeight = g.Max(e => e.Weight)
                })
                .ToList();

            return chartData;
        }

        // Əzələ Fokusu (Son 30 gündə hansı əzələlərə nə qədər vaxt ayrılıb)
        public async Task<List<MuscleFocusDTO>> GetMuscleFocusAsync(int userId, int days = 30)
        {
            var startDate = DateTime.UtcNow.AddDays(-days);
            var logs = await _exerciseLogRepository.FindAsync(e => e.UserId == userId && e.Date >= startDate);

            var totalSets = logs.Count();
            if (totalSets == 0) return new List<MuscleFocusDTO>();

            // Əzələ qrupuna görə qruplaşdırıb faizini hesablayırıq
            var focusData = logs
                .GroupBy(e => e.MuscleGroup)
                .Select(g => new MuscleFocusDTO
                {
                    MuscleGroup = g.Key,
                    // Riyazi düstur: (Bu əzələnin set sayı / Ümumi set sayı) * 100
                    Percentage = Math.Round((double)g.Count() / totalSets * 100, 1)
                })
                .OrderByDescending(x => x.Percentage)
                .ToList();

            return focusData;
        }
        // Son 7 günün statistikasını e-mail üçün gətirən metod
        public async Task<(int workoutsCompleted, double caloriesBurned, int exercisesDone)> GetWeeklyEmailStatsAsync(int userId)
        {
            var oneWeekAgo = DateTime.UtcNow.AddDays(-7);

            // 1. Son 1 həftədəki məşqlər
            var weeklyWorkouts = await _workoutLogRepository.FindAsync(w => w.UserId == userId && w.Date >= oneWeekAgo);

            // 2. Son 1 həftədəki hərəkətlər (setlər)
            var weeklyExercises = await _exerciseLogRepository.FindAsync(e => e.UserId == userId && e.Date >= oneWeekAgo);

            int workoutsCompleted = weeklyWorkouts.Count();
            double caloriesBurned = weeklyWorkouts.Sum(w => w.CaloriesBurned);
            int exercisesDone = weeklyExercises.Count();

            return (workoutsCompleted, caloriesBurned, exercisesDone);
        }
    }
}
