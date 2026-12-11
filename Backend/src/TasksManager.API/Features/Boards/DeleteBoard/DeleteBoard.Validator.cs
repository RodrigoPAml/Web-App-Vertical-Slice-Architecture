using FluentValidation;

namespace TasksManager.API.Features.Boards.DeleteBoard
{
    // No body to validate: the id comes from the route.
    public class DeleteBoardValidator : AbstractValidator<DeleteBoardCommand>
    {
    }
}
