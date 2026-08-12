using FluentValidation;
using EmsApiSystem.BLL.Dto.Employee;

namespace EMSBLL.Validators
{
    public class AddEmployeeValidator : AbstractValidator<AddEmployeeDto>
    {
        public AddEmployeeValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.LastName)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.Phone)
                .NotEmpty();

            RuleFor(x => x.Salary)
                .GreaterThan(0);

            RuleFor(x => x.DepartmentId)
                .GreaterThan(0);

            RuleFor(x => x.DesignationId)
                .GreaterThan(0);
        }
    }
}