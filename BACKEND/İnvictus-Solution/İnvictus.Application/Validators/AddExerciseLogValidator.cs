using FluentValidation;
using Invictus.Application.Abstractions.DTOs.Statistics;

namespace Invictus.Application.Validators
{
    public class AddExerciseLogValidator : AbstractValidator<AddExerciseLogDTO>
    {
        public AddExerciseLogValidator()
        {
            RuleFor(x => x.ExerciseName)
                .NotEmpty().WithMessage("Hərəkət adı mütləqdir.")
                .MaximumLength(100).WithMessage("Hərəkət adı 100 simvoldan uzun ola bilməz.");

            RuleFor(x => x.MuscleGroup)
                .NotEmpty().WithMessage("Əzələ qrupu mütləqdir.")
                .MaximumLength(50).WithMessage("Əzələ qrupu 50 simvoldan uzun ola bilməz.");

            RuleFor(x => x.Weight)
                .GreaterThanOrEqualTo(0).WithMessage("Çəki mənfi ola bilməz.");

            RuleFor(x => x.Reps)
                .GreaterThan(0).WithMessage("Təkrar sayı 0-dan böyük olmalıdır.");

            RuleFor(x => x.Sets)
                .GreaterThanOrEqualTo(0).WithMessage("Set sayı mənfi ola bilməz.");
        }
    }
}
