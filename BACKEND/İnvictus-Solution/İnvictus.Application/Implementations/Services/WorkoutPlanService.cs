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
    public class WorkoutPlanService : IWorkoutPlanService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGenericRepository<WorkoutPlan> _workoutPlanRepo;
        private readonly IGeminiService _geminiService;
        private readonly IGenericRepository<WorkoutDay> _workoutDayRepo;
        private readonly IGenericRepository<WorkoutExercise> _workoutExerciseRepo;

        public WorkoutPlanService(
            IUnitOfWork unitOfWork,
            IGenericRepository<WorkoutPlan> workoutPlanRepo,
            IGeminiService geminiService,
            IGenericRepository<WorkoutDay> workoutDayRepo,
            IGenericRepository<WorkoutExercise> workoutExerciseRepo)
        {
            _unitOfWork = unitOfWork;
            _workoutPlanRepo = workoutPlanRepo;
            _geminiService = geminiService;
            _workoutDayRepo = workoutDayRepo;
            _workoutExerciseRepo = workoutExerciseRepo;
        }

        public async Task<bool> SaveAiGeneratedPlanAsync(int userId, string planText)
        {
            // 1. Əvvəl AI-dən səliqəli DTO alırıq (uğursuz olarsa köhnə planlar dəyişmir)
            var planDto = await _geminiService.ConvertPlanTextToJsonAsync(planText);
            if (planDto == null) return false;

            // 2. İstifadəçinin əvvəlki aktiv planlarını tapıb deaktiv edirik
            var existingActivePlans = await _workoutPlanRepo.FindAsync(p => p.UserId == userId && p.IsCurrent);
            foreach (var oldPlan in existingActivePlans)
            {
                oldPlan.IsCurrent = false;
                _workoutPlanRepo.Update(oldPlan);
            }

            // 2. DTO-nu sənin Modellərinə (Entity) Map edirik
            var newPlan = new WorkoutPlan
            {
                UserId = userId,
                Name = planDto.Name ?? "Yeni Süni İntellekt Planı",
                Difficulty = planDto.Difficulty ?? "Orta",
                DurationWeeks = planDto.DurationWeeks == 0 ? 4 : planDto.DurationWeeks,
                IsCurrent = true
            };

            foreach (var day in planDto.Days)
            {
                var newDay = new WorkoutDay
                {
                    DayNumber = day.DayNumber,
                    MuscleGroup = day.MuscleGroup ?? "Ümumi Bədən"
                };

                foreach (var ex in day.Exercises)
                {
                    newDay.Exercises.Add(new WorkoutExercise
                    {
                        ExerciseName = ex.ExerciseName ?? "Hərəkət",
                        Sets = ex.Sets == 0 ? 3 : ex.Sets,
                        Reps = ParseReps(ex.Reps),
                        Note = ex.Note
                    });
                }
                newPlan.WorkoutDays.Add(newDay);
            }

            // 3. Bazaya yazırıq (Generic Repo və UnitOfWork vasitəsilə)
            await _workoutPlanRepo.AddAsync(newPlan);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
        private int ParseReps(string reps)
        {
            if (string.IsNullOrEmpty(reps)) return 12;
            // "10-12" gəlsə ilk rəqəmi götür
            var first = reps.Split('-')[0].Trim();
            return int.TryParse(first, out int result) ? result : 12;
        }
        public async Task<WorkoutPlan> GetCurrentPlanAsync(int userId)
        {
            // 1. İstifadəçinin aktiv planını tapırıq
            var plans = await _workoutPlanRepo.FindAsync(p => p.UserId == userId && p.IsCurrent);
            var currentPlan = plans.FirstOrDefault();

            if (currentPlan == null)
                return null;

            // 2. Bu plana aid olan Günləri (WorkoutDays) tapırıq (Id sənin Base modelindən gəlir)
            var days = await _workoutDayRepo.FindAsync(d => d.WorkoutPlanId == currentPlan.Id);

            // 3. Hər günə aid olan Məşqləri (WorkoutExercises) tapıb içinə doldururuq
            foreach (var day in days)
            {
                var exercises = await _workoutExerciseRepo.FindAsync(e => e.WorkoutDayId == day.Id);
                day.Exercises = exercises.ToList();
            }

            currentPlan.WorkoutDays = days.ToList();

            return currentPlan;
        }

    }
}
