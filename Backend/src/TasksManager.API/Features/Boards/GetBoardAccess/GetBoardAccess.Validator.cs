using FluentValidation;

namespace TasksManager.API.Features.Boards.GetBoardAccess
{
    public class GetBoardAccessValidator : AbstractValidator<GetBoardAccessQuery>
    {
        public GetBoardAccessValidator()
        {
            RuleFor(x => x.BoardId).GreaterThan(0).WithMessage("Invalid board.");
        }
    }
}
