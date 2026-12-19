using Invictus.Application.Abstractions.DTOs.Habit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Application.Abstractions.Services
{
    public interface IHabitService
    {
        Task CreateAsync(CreateHabitDTO createHabitDTO);

        // İstifadəçinin bütün vərdişlərini gətirmək
        Task<List<GetHabitDTO>> GetAllByUserIdAsync(int userId, bool includeAll = false);

        // Vərdişi silmək (Soft delete - passiv etmək)
        Task DeleteAsync(int id);
        Task UpdateAsync(UpdateHabitDTO updateHabitDTO);
        Task<GetHabitDTO> GetByIdAsync(int id);
        // Vərdişi bu gün üçün qeyd etmək (və ya ləğv etmək)
        Task ToggleLogAsync(HabitLogDTO habitLogDTO);
    }
}
