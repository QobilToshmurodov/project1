using Xunit;
using FluentValidation.TestHelper;
using Project1.Models;
using Project1.Validator;
using System.Data;

namespace Project1.Tests
{
    public class RoleValidatorTests
    {
        private readonly RoleValidator _validator = new RoleValidator();

        [Fact]
        public void Should_Have_Error_When_Name_Is_Empty()
        {
            var model = new RolesModel { Name = "" };
            var result = _validator.TestValidate(model);
            result.ShouldHaveValidationErrorFor(r => r.Name);
        }

        [Fact]
        public void Should_Have_Error_When_Name_Is_Too_Short()
        {
            var model = new RolesModel { Name = "Ad" }; // < 3 ta harf
            var result = _validator.TestValidate(model);
            result.ShouldHaveValidationErrorFor(r => r.Name);
        }

        [Fact]
        public void Should_Not_Have_Error_When_Name_Is_Valid()
        {
            var model = new RolesModel { Name = "Admin" };
            var result = _validator.TestValidate(model);
            result.ShouldNotHaveValidationErrorFor(r => r.Name);
        }
    }
}
