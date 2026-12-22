using FluentValidation;
using EmsApiSystem.BLL.Dto.Leave;

namespace EMSBLL.Validators
{
    public class AddLeaveValidator
        : AbstractValidator<AddLeaveDto>
    {
        public AddLeaveValidator()
        {
            RuleFor(x => x.EmployeeId)
                .GreaterThan(0);

            RuleFor(x => x.FromDate)
                .NotEmpty();

            RuleFor(x => x.ToDate)
                .NotEmpty()
                .GreaterThanOrEqualTo(x => x.FromDate)
                .WithMessage(
                    "ToDate must be greater than or equal to FromDate.");

            RuleFor(x => x.Reason)
                .NotEmpty()
                .MaximumLength(500);
        }
    }
}