using Invictus.Application.Abstractions.DTOs.Habit;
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
    public class HabitService : IHabitService
    {
        private readonly IGenericRepository<Habit> _habitRepository;
        private readonly IGenericRepository<HabitLog> _logRepository;
        private readonly IUnitOfWork _unitOfWork;

        public HabitService(IGenericRepository<Habit> habitRepository, IGenericRepository<HabitLog> logRepository, IUnitOfWork unitOfWork)
        {
            _habitRepository = habitRepository;
            _logRepository = logRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task CreateAsync(CreateHabitDTO dto)
        {
            // 1. Yoxlayırıq: Bu adda vərdiş varmı? (Həm aktiv, həm silinmişlərə baxırıq)
            var existingHabits = await _habitRepository.FindAsync(x => x.UserId == dto.UserId && x.Name == dto.Name);
            var existingHabit = existingHabits.FirstOrDefault();

            if (existingHabit != null)
            {
                // A) Əgər var və SİLİNİBSƏ -> Bərpa edirik (Restore)
                if (existingHabit.IsDeleted)
                {
                    existingHabit.IsDeleted = false; // Arxivdən çıxar
                    existingHabit.IsActive = true;   // Aktiv et

                    _habitRepository.Update(existingHabit);
                    await _unitOfWork.SaveChangesAsync();
                    return; // Proses bitdi, yeni vərdiş yaratmağa ehtiyac yoxdur
                }

                // B) Əgər var və AKTİVDİRSƏ -> Xəta
                throw new Exception($"'{dto.Name}' adlı vərdiş artıq mövcuddur! Zəhmət olmasa başqa ad seçin.");
            }

            // 2. Heç biri yoxdursa -> Yeni vərdiş yaradılır
            var habit = new Habit
            {
                Name = dto.Name,
                UserId = dto.UserId,
                IsActive = true,
                IsDeleted = false, // Yeni yaranan silinmiş olmur
                CreatedAt = DateTime.UtcNow
            };

            await _habitRepository.AddAsync(habit);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<GetHabitDTO>> GetAllByUserIdAsync(int userId, bool includeAll = false)
        {
            var habits = includeAll
    ? await _habitRepository.FindAsync(x => x.UserId == userId)
    : await _habitRepository.FindAsync(x => x.UserId == userId && x.IsActive && !x.IsDeleted);

            // Logs üçün filter (yalnız tamamlananlar)
            var allLogs = await _logRepository.FindAsync(x => x.Habit.UserId == userId && x.IsCompleted);
            var today = DateTime.Today;

            var habitDtos = habits.Select(h =>
            {
                var habitLogsDates = allLogs
                    .Where(l => l.HabitId == h.Id)
                    .Select(l => l.Date)
                    .ToList();

                return new GetHabitDTO
                {
                    Id = h.Id,
                    Name = h.Name,
                    IsActive = h.IsActive,
                    IsDeleted = h.IsDeleted, // DTO-ya əlavə etdik
                    IsCompletedToday = habitLogsDates.Any(d => d.Date == today),
                    CurrentStreak = h.CurrentStreak,
                    LongestStreak = h.LongestStreak,
                    History = habitLogsDates
                            .OrderByDescending(d => d)
                            .Take(30)
                            .ToList()
                };
            }).ToList();

            return habitDtos;
        }

        public async Task DeleteAsync(int id)
        {
            var habit = await _habitRepository.GetByIdAsync(id);
            if (habit == null) throw new Exception("Vərdiş tapılmadı");

            // SOFT DELETE: Bazadan silmirik, sadəcə bayrağı dəyişirik
            habit.IsDeleted = true;

            // İstəyə bağlı: Arxivlənən vərdiş passiv də olsun
            // habit.IsActive = false; 

            _habitRepository.Update(habit);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateAsync(UpdateHabitDTO dto)
        {
            var habit = await _habitRepository.GetByIdAsync(dto.Id);

            if (habit == null) throw new Exception("Vərdiş tapılmadı!");

            habit.Name = dto.Name;
            habit.IsActive = dto.IsActive;
            // Update zamanı IsDeleted dəyişmirik, onu ancaq Delete və Create idarə edir.

            _habitRepository.Update(habit);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<GetHabitDTO> GetByIdAsync(int id)
        {
            var habit = await _habitRepository.GetByIdAsync(id);
            if (habit == null) return null;

            return new GetHabitDTO
            {
                Id = habit.Id,
                Name = habit.Name,
                IsActive = habit.IsActive,
                IsDeleted = habit.IsDeleted,
                CurrentStreak = habit.CurrentStreak,
                LongestStreak = habit.LongestStreak
            };
        }

        public async Task ToggleLogAsync(HabitLogDTO dto)
        {
            var today = DateTime.Today;

            var logs = await _logRepository.FindAsync(x => x.HabitId == dto.HabitId && x.Date == today);
            var existingLog = logs.FirstOrDefault();

            if (existingLog == null)
            {
                var newLog = new HabitLog
                {
                    HabitId = dto.HabitId,
                    Date = today,
                    IsCompleted = true
                };
                await _logRepository.AddAsync(newLog);
            }
            else
            {
                existingLog.IsCompleted = !existingLog.IsCompleted;
                _logRepository.Update(existingLog);
            }

            await _unitOfWork.SaveChangesAsync();

            // Streak hesablama məntiqi
            var habit = await _habitRepository.GetByIdAsync(dto.HabitId);
            var allCompletedLogs = await _logRepository.FindAsync(x => x.HabitId == dto.HabitId && x.IsCompleted);
            var completedDates = allCompletedLogs.Select(x => x.Date).ToList();

            int newCurrentStreak = CalculateStreak(completedDates);

            habit.CurrentStreak = newCurrentStreak;

            if (newCurrentStreak > habit.LongestStreak)
            {
                habit.LongestStreak = newCurrentStreak;
            }

            _habitRepository.Update(habit);
            await _unitOfWork.SaveChangesAsync();
        }

        private int CalculateStreak(List<DateTime> completedDates)
        {
            if (completedDates == null || !completedDates.Any())
                return 0;

            var sortedDates = completedDates.OrderByDescending(d => d.Date).Distinct().ToList();

            int streak = 0;
            var checkDate = DateTime.Today;

            // Əgər bu gün hələ tamamlamayıbsa, dünəndən hesabla ki, streak qırılmasın
            if (!sortedDates.Contains(checkDate))
            {
                checkDate = checkDate.AddDays(-1);
            }

            while (sortedDates.Contains(checkDate))
            {
                streak++;
                checkDate = checkDate.AddDays(-1);
            }

            return streak;
        }
    }
}
