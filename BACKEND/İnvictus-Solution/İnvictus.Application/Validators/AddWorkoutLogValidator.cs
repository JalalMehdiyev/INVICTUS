using FluentValidation;
using Invictus.Application.Abstractions.DTOs.Statistics;

namespace Invictus.Application.Validators
{
    public class AddWorkoutLogValidator : AbstractValidator<AddWorkoutLogDTO>
    {
        public AddWorkoutLogValidator()
        {
            RuleFor(x => x.WorkoutDayId)
                .GreaterThan(0).WithMessage("Düzgün məşq günü seçilməlidir.");

            RuleFor(x => x.DurationMinutes)
                .InclusiveBetween(0, 1440).WithMessage("Məşq müddəti 0–1440 dəqiqə aralığında olmalıdır.");

            RuleFor(x => x.CaloriesBurned)
                .InclusiveBetween(0, 10000).WithMessage("Kalori 0–10000 aralığında olmalıdır.");
        }
    }
}
