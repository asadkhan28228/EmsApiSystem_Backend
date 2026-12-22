using FluentValidation;
using EmsApiSystem.BLL.Dto.Department;

namespace EMSBLL.Validators
{
    public class UpdateDepartmentValidator
        : AbstractValidator<UpdateDepartmentDto>
    {
        public UpdateDepartmentValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0);

            RuleFor(x => x.DepartmentName)
                .NotEmpty()
                .MaximumLength(100);
        }
    }
}