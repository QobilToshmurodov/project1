using FluentValidation;
using Project1.Models;

namespace Project1.Validator
{
    public class ProductValidator : AbstractValidator<ProductsModel>
    {
        public ProductValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Mahsulot nomi bo‘sh bo‘lmasligi kerak")
                .MinimumLength(2).WithMessage("Mahsulot nomi kamida 2 ta belgidan iborat bo‘lishi kerak");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Narx 0 dan katta bo‘lishi kerak");

            RuleFor(x => x.CreateDat)
                .LessThanOrEqualTo(DateTime.Now).WithMessage("Yaratilgan sana hozirgi vaqtdan oldin bo‘lishi kerak");
        }
    }
}
