using FluentValidation;

namespace TasksManager.API.Features.Boards.UpdateStep
{
    public class UpdateStepValidator : AbstractValidator<UpdateStepCommand>
    {
        public UpdateStepValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(255).WithMessage("Name is too long.");
        }
    }
}
