using FluentValidation;
using EmsApiSystem.BLL.Dto.Attendance;

namespace EMSBLL.Validators
{
    public class CheckInValidator
        : AbstractValidator<CheckInDto>
    {
        public CheckInValidator()
        {
            RuleFor(x => x.EmployeeId)
                .GreaterThan(0)
                .WithMessage("Valid Employee ID is required.");
        }
    }
}