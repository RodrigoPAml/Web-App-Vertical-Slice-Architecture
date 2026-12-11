using FluentValidation;

namespace TasksManager.API.Features.Boards.SetBoardAccess
{
    public class SetBoardAccessValidator : AbstractValidator<SetBoardAccessCommand>
    {
        public SetBoardAccessValidator()
        {
            RuleFor(x => x.BoardId).GreaterThan(0).WithMessage("Invalid board.");
            RuleFor(x => x.UserId).NotEmpty().WithMessage("Invalid user.");
            RuleFor(x => x.AccessLevel)
                .IsInEnum().When(x => x.AccessLevel.HasValue).WithMessage("Invalid access level.");
        }
    }
}
