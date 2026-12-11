using FluentValidation;

namespace TasksManager.API.Features.Boards.CreateStep
{
    public class CreateStepValidator : AbstractValidator<CreateStepCommand>
    {
        public CreateStepValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(255).WithMessage("Name is too long.");
        }
    }
}
