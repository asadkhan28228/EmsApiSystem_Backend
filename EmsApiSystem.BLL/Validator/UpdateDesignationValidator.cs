using FluentValidation;
using EmsApiSystem.BLL.Dto.Designation;

namespace EMSBLL.Validators
{
    public class UpdateDesignationValidator
        : AbstractValidator<UpdateDesignationDto>
    {
        public UpdateDesignationValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0);

            RuleFor(x => x.DesignationName)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.DepartmentId)
                .GreaterThan(0);
        }
    }
}