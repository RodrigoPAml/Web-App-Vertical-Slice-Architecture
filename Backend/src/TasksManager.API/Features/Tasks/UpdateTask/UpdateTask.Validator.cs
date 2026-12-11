using FluentValidation;

namespace TasksManager.API.Features.Tasks.UpdateTask
{
    public class UpdateTaskValidator : AbstractValidator<UpdateTaskCommand>
    {
        public UpdateTaskValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(255).WithMessage("Title is too long.");

            RuleFor(x => x.Description)
                .MaximumLength(10000).WithMessage("Description is too long.");
        }
    }
}
