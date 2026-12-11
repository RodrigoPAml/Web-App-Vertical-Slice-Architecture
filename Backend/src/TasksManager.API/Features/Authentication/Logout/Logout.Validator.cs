using FluentValidation;

namespace TasksManager.API.Features.Authentication.Logout
{
    public class LogoutValidator : AbstractValidator<LogoutCommand>
    {
        public LogoutValidator()
        {
            RuleFor(x => x.Jti).NotEmpty().MaximumLength(64);
        }
    }
}
