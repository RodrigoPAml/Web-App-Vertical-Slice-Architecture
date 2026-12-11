using FluentValidation;

namespace TasksManager.API.Features.Authentication.UpdateMyAccount
{
    public class UpdateMyAccountValidator : AbstractValidator<UpdateMyAccountCommand>
    {
        public UpdateMyAccountValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(255).WithMessage("Name is too long.");

            When(x => !string.IsNullOrEmpty(x.NewPassword), () =>
            {
                RuleFor(x => x.CurrentPassword)
                    .NotEmpty().WithMessage("Current password is required to change the password.")
                    .MaximumLength(1024).WithMessage("Password is too long.");

                RuleFor(x => x.NewPassword)
                    .MinimumLength(10).WithMessage("Password must be at least 10 characters.")
                    .MaximumLength(1024).WithMessage("Password is too long.");
            });
        }
    }
}
