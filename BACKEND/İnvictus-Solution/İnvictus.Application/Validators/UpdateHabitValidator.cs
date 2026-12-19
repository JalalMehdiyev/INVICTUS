using FluentValidation;
using Invictus.Application.Abstractions.DTOs.Habit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Application.Validators
{
    public class UpdateHabitValidator : AbstractValidator<UpdateHabitDTO>
    {
        public UpdateHabitValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Yenilənəcək vərdişin ID-si düzgün deyil.");


            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Vərdişin adı boş ola bilməz.")
                .MinimumLength(3).WithMessage("Vərdişin adı ən azı 3 hərf olmalıdır.")
                .MaximumLength(50).WithMessage("Vərdişin adı çox uzundur.");
        }
    }
}
