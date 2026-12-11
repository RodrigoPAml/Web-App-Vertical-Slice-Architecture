using TasksManager.API.Features.Authentication.Login;
using TasksManager.API.Features.Authentication.Logout;
using TasksManager.API.Features.Authentication.UpdateMyAccount;

namespace TasksManager.UnitTests.Validators
{
    public class LoginValidatorTests
    {
        private readonly LoginValidator _validator = new();

        [Fact]
        public void ValidCredentials_Pass() =>
            ValidationAssert.Valid(_validator, new LoginCommand { Email = "jane@example.com", Password = "a-long-password" });

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void MissingEmail_Fails(string email) =>
            ValidationAssert.Invalid(_validator, new LoginCommand { Email = email, Password = "a-long-password" }, "Email is required.");

        [Fact]
        public void MalformedEmail_Fails() =>
            ValidationAssert.Invalid(_validator, new LoginCommand { Email = "nope", Password = "a-long-password" }, "Invalid email.");

        [Fact]
        public void MissingPassword_Fails() =>
            ValidationAssert.Invalid(_validator, new LoginCommand { Email = "jane@example.com", Password = "" }, "Password is required.");

        [Fact]
        public void ShortPassword_Fails() =>
            ValidationAssert.Invalid(_validator, new LoginCommand { Email = "jane@example.com", Password = "short" }, "Password must be at least 10 characters.");

        [Fact]
        public void HugePassword_Fails() =>
            ValidationAssert.Invalid(_validator, new LoginCommand { Email = "jane@example.com", Password = new string('a', 1025) }, "Password is too long.");
    }

    public class LogoutValidatorTests
    {
        private readonly LogoutValidator _validator = new();

        [Fact]
        public void WithJti_Passes() =>
            ValidationAssert.Valid(_validator, new LogoutCommand { Jti = Guid.NewGuid().ToString() });

        [Fact]
        public void MissingJti_Fails() =>
            ValidationAssert.Invalid(_validator, new LogoutCommand { Jti = "" });

        [Fact]
        public void JtiOver64Characters_Fails() =>
            ValidationAssert.Invalid(_validator, new LogoutCommand { Jti = new string('a', 65) });
    }

    public class UpdateMyAccountValidatorTests
    {
        private readonly UpdateMyAccountValidator _validator = new();

        [Fact]
        public void NameOnly_Passes() =>
            ValidationAssert.Valid(_validator, new UpdateMyAccountCommand { Name = "Jane" });

        [Fact]
        public void MissingName_Fails() =>
            ValidationAssert.Invalid(_validator, new UpdateMyAccountCommand { Name = "" }, "Name is required.");

        [Fact]
        public void ChangingPasswordWithoutCurrentOne_Fails() =>
            ValidationAssert.Invalid(
                _validator,
                new UpdateMyAccountCommand { Name = "Jane", NewPassword = "a-long-new-password" },
                "Current password is required to change the password.");

        [Fact]
        public void ChangingPasswordWithCurrentOne_Passes() =>
            ValidationAssert.Valid(
                _validator,
                new UpdateMyAccountCommand { Name = "Jane", CurrentPassword = "old-password-1", NewPassword = "a-long-new-password" });

        [Fact]
        public void ShortNewPassword_Fails() =>
            ValidationAssert.Invalid(
                _validator,
                new UpdateMyAccountCommand { Name = "Jane", CurrentPassword = "old-password-1", NewPassword = "short" },
                "Password must be at least 10 characters.");
    }
}
