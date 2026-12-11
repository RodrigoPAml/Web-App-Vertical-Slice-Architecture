using FluentValidation;

namespace TasksManager.API.Features.Boards.DeleteStep
{
    // No body to validate: both ids come from the route.
    public class DeleteStepValidator : AbstractValidator<DeleteStepCommand>
    {
    }
}
