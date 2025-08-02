using Xunit;
using FluentValidation.TestHelper;
using Project1.Models;
using Project1.Validator;

namespace Project1.Tests
{
    public class UserValidatorTests
    {
        private readonly UserValidator _validator = new UserValidator();

        [Fact]
        public void Should_Have_Error_When_Username_Is_Empty()
        {
            var model = new UsersModel { UserName = "" };
            var result = _validator.TestValidate(model);
            result.ShouldHaveValidationErrorFor(u => u.UserName);
        }

        [Fact]
        public void Should_Have_Error_When_Password_Is_Short()
        {
            var model = new UsersModel { PasswordHash = "123" };
            var result = _validator.TestValidate(model);
            result.ShouldHaveValidationErrorFor(u => u.PasswordHash);
        }

        [Fact]
        public void Should_Not_Have_Error_When_Fields_Are_Valid()
        {
            var model = new UsersModel
            {
                UserName = "qobil11",
                PasswordHash = "StrongPassword123"
            };
            var result = _validator.TestValidate(model);
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
