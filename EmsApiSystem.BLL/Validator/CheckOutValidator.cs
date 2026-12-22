using FluentValidation;
using EmsApiSystem.BLL.Dto.Attendance;

namespace EMSBLL.Validators
{
    public class CheckOutValidator
        : AbstractValidator<CheckOutDto>
    {
        public CheckOutValidator()
        {
            RuleFor(x => x.EmployeeId)
                .GreaterThan(0)
                .WithMessage("Valid Employee ID is required.");
        }
    }
}