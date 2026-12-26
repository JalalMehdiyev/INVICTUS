using FluentValidation;
using Invictus.Application.Abstractions.DTOs.Auth;

namespace Invictus.Application.Validators
{
    public class ResetPasswordValidator : AbstractValidator<ResetPasswordDTO>
    {
        public ResetPasswordValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email mütləq yazılmalıdır.")
                .EmailAddress().WithMessage("Düzgün email ünvanı daxil edin.");

            RuleFor(x => x.Token)
                .NotEmpty().WithMessage("Sıfırlama kodu boş ola bilməz.");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("Yeni şifrə mütləq yazılmalıdır.")
                .MinimumLength(6).WithMessage("Yeni şifrə ən azı 6 simvol olmalıdır.");
        }
    }
}
