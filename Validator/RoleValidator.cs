using FluentValidation;
using Project1.Models;

namespace Project1.Validator
{
    public class RoleValidator : AbstractValidator<RolesModel>
    {
        public RoleValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Rol nomi bo‘sh bo‘lmasligi kerak")
                .MinimumLength(3).WithMessage("Rol nomi kamida 3 ta belgidan iborat bo‘lishi kerak");
        }
    }
}
