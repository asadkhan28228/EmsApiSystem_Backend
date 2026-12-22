using FluentValidation;
using EmsApiSystem.BLL.Dto.Designation;

namespace EMSBLL.Validators
{
    public class AddDesignationValidator
        : AbstractValidator<AddDesignationDto>
    {
        public AddDesignationValidator()
        {
            RuleFor(x => x.DesignationName)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.DepartmentId)
                .GreaterThan(0);
        }
    }
}