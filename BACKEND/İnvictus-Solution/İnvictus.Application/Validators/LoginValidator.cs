using FluentValidation;
using Invictus.Application.Abstractions.DTOs.Auth;

namespace Invictus.Application.Validators
{
    public class LoginValidator : AbstractValidator<LoginDTO>
    {
        public LoginValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email mütləq yazılmalıdır.")
                .EmailAddress().WithMessage("Düzgün email ünvanı daxil edin.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Şifrə mütləq yazılmalıdır.");
        }
    }
}
