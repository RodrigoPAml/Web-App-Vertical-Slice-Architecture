using TasksManager.API.Features.AdminUsers.CreateUser;
using TasksManager.API.Features.AdminUsers.DeleteUser;
using TasksManager.API.Features.AdminUsers.GetUsersPaged;
using TasksManager.API.Features.AdminUsers.UpdateUser;
using TasksManager.Database.Enums;

namespace TasksManager.UnitTests.Validators
{
    public class CreateUserValidatorTests
    {
        private readonly CreateUserValidator _validator = new();

        private static CreateUserCommand Valid() => new()
        {
            Name = "Jane Doe",
            Email = "jane@example.com",
            Password = "a-long-password",
            Profile = UserProfileEnum.Normal,
        };

        [Fact]
        public void ValidCommand_Passes() => ValidationAssert.Valid(_validator, Valid());

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void MissingName_Fails(string name)
        {
            var c = Valid(); c.Name = name;
            ValidationAssert.Invalid(_validator, c, "Name is required.");
        }

        [Fact]
        public void NameOver255_Fails()
        {
            var c = Valid(); c.Name = new string('a', 256);
            ValidationAssert.Invalid(_validator, c, "Name is too long.");
        }

        [Theory]
        [InlineData("")]
        [InlineData("not-an-email")]
        public void BadEmail_Fails(string email)
        {
            var c = Valid(); c.Email = email;
            ValidationAssert.Invalid(_validator, c);
        }

        [Fact]
        public void PasswordShorterThan10_Fails()
        {
            var c = Valid(); c.Password = "short";
            ValidationAssert.Invalid(_validator, c, "Password must be at least 10 characters.");
        }

        [Fact]
        public void PasswordWithExactly10Characters_Passes()
        {
            var c = Valid(); c.Password = new string('x', 10);
            ValidationAssert.Valid(_validator, c);
        }

        [Fact]
        public void UnknownProfile_Fails()
        {
            var c = Valid(); c.Profile = (UserProfileEnum)99;
            ValidationAssert.Invalid(_validator, c, "Invalid profile.");
        }
    }

    public class UpdateUserValidatorTests
    {
        private readonly UpdateUserValidator _validator = new();

        private static UpdateUserCommand Valid() => new()
        {
            Id = Guid.NewGuid(),
            Name = "Jane Doe",
            Email = "jane@example.com",
            Profile = UserProfileEnum.Admin,
            Active = true,
        };

        [Fact]
        public void WithoutPassword_Passes() => ValidationAssert.Valid(_validator, Valid());

        [Fact]
        public void WithValidNewPassword_Passes()
        {
            var c = Valid(); c.NewPassword = "another-long-password";
            ValidationAssert.Valid(_validator, c);
        }

        [Fact]
        public void ShortNewPassword_Fails()
        {
            var c = Valid(); c.NewPassword = "short";
            ValidationAssert.Invalid(_validator, c, "Password must be at least 10 characters.");
        }

        [Fact]
        public void EmptyNewPassword_IsTreatedAsNoChange()
        {
            var c = Valid(); c.NewPassword = "";
            ValidationAssert.Valid(_validator, c);
        }

        [Fact]
        public void MissingName_Fails()
        {
            var c = Valid(); c.Name = " ";
            ValidationAssert.Invalid(_validator, c, "Name is required.");
        }

        [Fact]
        public void InvalidEmail_Fails()
        {
            var c = Valid(); c.Email = "nope";
            ValidationAssert.Invalid(_validator, c, "Invalid email.");
        }
    }

    public class DeleteUserValidatorTests
    {
        private readonly DeleteUserValidator _validator = new();

        [Fact]
        public void EmptyId_Fails() =>
            ValidationAssert.Invalid(_validator, new DeleteUserCommand { Id = Guid.Empty }, "Invalid user.");

        [Fact]
        public void RealId_Passes() =>
            ValidationAssert.Valid(_validator, new DeleteUserCommand { Id = Guid.NewGuid() });
    }

    public class GetUsersPagedValidatorTests
    {
        private readonly GetUsersPagedValidator _validator = new();

        [Fact]
        public void Defaults_Pass() => ValidationAssert.Valid(_validator, new GetUsersPagedQuery());

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void InvalidPage_Fails(int page) =>
            ValidationAssert.Invalid(_validator, new GetUsersPagedQuery(page: page), "Invalid page.");

        [Theory]
        [InlineData(0)]
        [InlineData(101)]
        public void PageSizeOutOfRange_Fails(int size) =>
            ValidationAssert.Invalid(_validator, new GetUsersPagedQuery(pageSize: size), "Page size must be between 1 and 100.");

        [Theory]
        [InlineData(1)]
        [InlineData(100)]
        public void PageSizeLimits_Pass(int size) =>
            ValidationAssert.Valid(_validator, new GetUsersPagedQuery(pageSize: size));

        [Fact]
        public void SearchOver100_Fails() =>
            ValidationAssert.Invalid(_validator, new GetUsersPagedQuery(search: new string('a', 101)), "Search must be at most 100 characters.");

        [Fact]
        public void UnknownProfile_Fails() =>
            ValidationAssert.Invalid(_validator, new GetUsersPagedQuery(profile: (UserProfileEnum)9), "Invalid profile.");

        [Fact]
        public void UnknownSort_Fails() =>
            ValidationAssert.Invalid(_validator, new GetUsersPagedQuery(sort: (AdminUserSortEnum)99), "Invalid sort order.");
    }
}
