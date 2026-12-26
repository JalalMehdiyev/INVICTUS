using FluentValidation;
using Invictus.Application.Abstractions.DTOs.Auth;

namespace Invictus.Application.Validators
{
    public class RegisterValidator : AbstractValidator<RegisterDTO>
    {
        public RegisterValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Ad və soyad mütləq yazılmalıdır.")
                .MinimumLength(2).WithMessage("Ad ən azı 2 simvol olmalıdır.")
                .MaximumLength(100).WithMessage("Ad 100 simvoldan uzun ola bilməz.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email mütləq yazılmalıdır.")
                .EmailAddress().WithMessage("Düzgün email ünvanı daxil edin.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Şifrə mütləq yazılmalıdır.")
                .MinimumLength(6).WithMessage("Şifrə ən azı 6 simvol olmalıdır.");

            RuleFor(x => x.ConfirmPassword)
                .Equal(x => x.Password).WithMessage("Şifrələr uyğun gəlmir.");
        }
    }
}
