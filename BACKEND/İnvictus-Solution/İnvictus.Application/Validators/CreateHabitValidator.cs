using FluentValidation;
using Invictus.Application.Abstractions.DTOs.Habit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Application.Validators
{
    public class CreateHabitValidator : AbstractValidator<CreateHabitDTO>
    {
        public CreateHabitValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Vərdişin adı mütləq yazılmalıdır!")
                .NotNull().WithMessage("Ad sahəsi boş buraxıla bilməz!");
            RuleFor(x => x.Name)
                    .MaximumLength(50).WithMessage("Vərdişin adı 50 hərfdən uzun ola bilməz.");

            RuleFor(x => x.Name)
                    .MinimumLength(3).WithMessage("Vərdişin adı ən azı 3 hərf olmalıdır.");
        }
    }
}
