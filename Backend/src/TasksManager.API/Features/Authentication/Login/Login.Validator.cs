using FluentValidation;

namespace TasksManager.API.Features.Authentication.Login
{
    public class LoginValidator : AbstractValidator<LoginCommand>
    {
        public LoginValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .MaximumLength(1024).WithMessage("Email is too long.")
                .EmailAddress().WithMessage("Invalid email.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MaximumLength(1024).WithMessage("Password is too long.")
                .MinimumLength(10).WithMessage("Password must be at least 10 characters.");
        }
    }
}
