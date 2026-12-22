using FluentValidation;
using EmsApiSystem.BLL.Dto.Department;

namespace EMSBLL.Validators
{
    public class AddDepartmentValidator
        : AbstractValidator<AddDepartmentDto>
    {
        public AddDepartmentValidator()
        {
            RuleFor(x => x.DepartmentName)
                .NotEmpty()
                .MaximumLength(100);
        }
    }
}