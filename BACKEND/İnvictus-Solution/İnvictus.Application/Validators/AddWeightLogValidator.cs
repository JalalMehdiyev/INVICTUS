using FluentValidation;
using Invictus.Application.Abstractions.DTOs.Statistics;

namespace Invictus.Application.Validators
{
    public class AddWeightLogValidator : AbstractValidator<AddWeightLogDTO>
    {
        public AddWeightLogValidator()
        {
            RuleFor(x => x.Weight)
                .GreaterThan(0).WithMessage("Çəki 0-dan böyük olmalıdır.")
                .LessThanOrEqualTo(400).WithMessage("Çəki 400 kg-dan çox ola bilməz.");
        }
    }
}
