using Xunit;
using FluentValidation.TestHelper;
using Project1.Models;
using Project1.Validator;

namespace Project1.Tests
{
    public class ProductValidatorTests
    {
        private readonly ProductValidator _validator = new ProductValidator();

        [Fact]
        public void Should_Have_Error_When_Name_Is_Empty()
        {
            var model = new ProductsModel { Name = "" };
            var result = _validator.TestValidate(model);
            result.ShouldHaveValidationErrorFor(p => p.Name);
        }

        [Fact]
        public void Should_Not_Have_Error_When_Name_Is_Valid()
        {
            var model = new ProductsModel { Name = "Valid Product Name" };
            var result = _validator.TestValidate(model);
            result.ShouldNotHaveValidationErrorFor(p => p.Name);
        }
    }
}
