using FluentValidation;
using Invictus.Application.Abstractions.DTOs.Profile;

namespace Invictus.Application.Validators
{
    public class UpdateProfileValidator : AbstractValidator<UpdateProfileDto>
    {
        public UpdateProfileValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Ad və soyad mütləq yazılmalıdır.")
                .MaximumLength(100).WithMessage("Ad 100 simvoldan uzun ola bilməz.");

            RuleFor(x => x.EmailAddress)
                .EmailAddress().WithMessage("Düzgün email ünvanı daxil edin.")
                .When(x => !string.IsNullOrWhiteSpace(x.EmailAddress));

            RuleFor(x => x.PhoneNumber)
                .MaximumLength(30).WithMessage("Telefon nömrəsi 30 simvoldan uzun ola bilməz.")
                .When(x => !string.IsNullOrEmpty(x.PhoneNumber));

            RuleFor(x => x.Location)
                .MaximumLength(100).WithMessage("Məkan 100 simvoldan uzun ola bilməz.")
                .When(x => !string.IsNullOrEmpty(x.Location));

            RuleFor(x => x.Weight)
                .InclusiveBetween(20, 400).WithMessage("Çəki 20–400 kg aralığında olmalıdır.")
                .When(x => x.Weight.HasValue);

            RuleFor(x => x.Height)
                .InclusiveBetween(80, 260).WithMessage("Boy 80–260 sm aralığında olmalıdır.")
                .When(x => x.Height.HasValue);

            RuleFor(x => x.Age)
                .InclusiveBetween(10, 120).WithMessage("Yaş 10–120 aralığında olmalıdır.")
                .When(x => x.Age.HasValue);
        }
    }
}
