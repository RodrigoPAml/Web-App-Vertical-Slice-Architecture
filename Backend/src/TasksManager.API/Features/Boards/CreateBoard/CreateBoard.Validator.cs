using FluentValidation;

namespace TasksManager.API.Features.Boards.CreateBoard
{
    public class CreateBoardValidator : AbstractValidator<CreateBoardCommand>
    {
        public CreateBoardValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(255).WithMessage("Name is too long.");

            RuleFor(x => x.Description)
                .MaximumLength(5000).WithMessage("Description is too long.");
        }
    }
}
