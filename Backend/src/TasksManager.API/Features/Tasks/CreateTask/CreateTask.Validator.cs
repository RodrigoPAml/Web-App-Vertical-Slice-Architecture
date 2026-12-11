using FluentValidation;

namespace TasksManager.API.Features.Tasks.CreateTask
{
    public class CreateTaskValidator : AbstractValidator<CreateTaskCommand>
    {
        public CreateTaskValidator()
        {
            RuleFor(x => x.StepId)
                .GreaterThan(0).WithMessage("Step is required.");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(255).WithMessage("Title is too long.");

            RuleFor(x => x.Description)
                .MaximumLength(10000).WithMessage("Description is too long.");
        }
    }
}
