using FluentValidation;

namespace TasksManager.API.Features.Boards.GetMyBoards
{
    // No input to validate: the user comes from the authenticated token.
    public class GetMyBoardsValidator : AbstractValidator<GetMyBoardsQuery>
    {
    }
}
