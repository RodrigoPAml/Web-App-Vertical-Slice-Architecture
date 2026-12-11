using FluentValidation;

namespace TasksManager.API.Features.AdminUsers.CreateUser
{
    public class CreateUserValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(255).WithMessage("Name is too long.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .MaximumLength(255).WithMessage("Email is too long.")
                .EmailAddress().WithMessage("Invalid email.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(10).WithMessage("Password must be at least 10 characters.")
                .MaximumLength(1024).WithMessage("Password is too long.");

            RuleFor(x => x.Profile)
                .IsInEnum().WithMessage("Invalid profile.");
        }
    }
}
