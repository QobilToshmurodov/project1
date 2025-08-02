using Project1.Models;
using FluentValidation;

namespace Project1.Validator
{
    public class UserValidator : AbstractValidator<UsersModel>
    {
        public UserValidator()
        {
            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("UserName bo‘sh bo‘lmasligi kerak")
                .MinimumLength(3).WithMessage("Kamida 3ta belgi");

            RuleFor(x => x.PasswordHash)
                .NotEmpty().WithMessage("Parol kiritilishi kerak")
                .MinimumLength(6).WithMessage("Kamida 6 ta belgi");

            RuleFor(x => x.RoleId)
                .GreaterThan(0).WithMessage("RoleId 0 dan katta bo‘lishi kerak");
        }
    }
}
