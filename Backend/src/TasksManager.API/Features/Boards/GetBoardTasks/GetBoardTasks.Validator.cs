using FluentValidation;

namespace TasksManager.API.Features.Boards.GetBoardTasks
{
    public class GetBoardTasksValidator : AbstractValidator<GetBoardTasksQuery>
    {
        public GetBoardTasksValidator()
        {
            RuleFor(x => x.BoardId)
                .GreaterThan(0).WithMessage("Invalid board.");
        }
    }
}
