using FluentValidation;

namespace TasksManager.API.Features.Authentication.Me
{
    // No input to validate: the user comes from the authenticated token.
    public class MeValidator : AbstractValidator<MeQuery>
    {
    }
}
