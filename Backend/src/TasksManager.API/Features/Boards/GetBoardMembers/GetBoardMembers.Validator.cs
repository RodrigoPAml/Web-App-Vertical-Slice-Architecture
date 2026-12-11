using FluentValidation;

namespace TasksManager.API.Features.Boards.GetBoardMembers
{
    // No body to validate: the board id comes from the route.
    public class GetBoardMembersValidator : AbstractValidator<GetBoardMembersQuery>
    {
    }
}
