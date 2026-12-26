using FluentValidation;
using Invictus.Application.Abstractions.DTOs.Profile;

namespace Invictus.Application.Validators
{
    public class ChangePasswordValidator : AbstractValidator<ChangePasswordDto>
    {
        public ChangePasswordValidator()
        {
            RuleFor(x => x.CurrentPassword)
                .NotEmpty().WithMessage("Cari şifrə mütləq yazılmalıdır.");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("Yeni şifrə mütləq yazılmalıdır.")
                .MinimumLength(6).WithMessage("Yeni şifrə ən azı 6 simvol olmalıdır.");
        }
    }
}
