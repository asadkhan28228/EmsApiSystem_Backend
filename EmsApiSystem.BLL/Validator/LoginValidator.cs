using FluentValidation;
using EmsApiSystem.BLL.Dto.Authentication;

namespace EMSBLL.Validators
{
    public class LoginValidator
        : AbstractValidator<LoginDto>
    {
        public LoginValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.Password)
                .NotEmpty();
        }
    }
}