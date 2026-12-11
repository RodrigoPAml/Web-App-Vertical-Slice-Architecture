using FluentValidation;

namespace TasksManager.API.Features.AdminUsers.UpdateUser
{
    public class UpdateUserValidator : AbstractValidator<UpdateUserCommand>
    {
        public UpdateUserValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(255).WithMessage("Name is too long.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .MaximumLength(255).WithMessage("Email is too long.")
                .EmailAddress().WithMessage("Invalid email.");

            RuleFor(x => x.Profile)
                .IsInEnum().WithMessage("Invalid profile.");

            When(x => !string.IsNullOrEmpty(x.NewPassword), () =>
            {
                RuleFor(x => x.NewPassword)
                    .MinimumLength(10).WithMessage("Password must be at least 10 characters.")
                    .MaximumLength(1024).WithMessage("Password is too long.");
            });
        }
    }
}
