using FluentValidation;
using EmsApiSystem.BLL.Dto.Authentication;

namespace EMSBLL.Validators
{
    public class ChangePasswordValidator
        : AbstractValidator<ChangePasswordDto>
    {
        public ChangePasswordValidator()
        {
            RuleFor(x => x.CurrentPassword)
                .NotEmpty();

            RuleFor(x => x.NewPassword)
                .NotEmpty()
                .MinimumLength(8)
                .NotEqual(x => x.CurrentPassword)
                .WithMessage(
                    "New password must be different from current password.");
        }
    }
}