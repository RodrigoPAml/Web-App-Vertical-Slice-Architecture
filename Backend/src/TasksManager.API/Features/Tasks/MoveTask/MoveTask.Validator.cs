using FluentValidation;

namespace TasksManager.API.Features.Tasks.MoveTask
{
    public class MoveTaskValidator : AbstractValidator<MoveTaskCommand>
    {
        public MoveTaskValidator()
        {
            RuleFor(x => x.StepId)
                .GreaterThan(0).WithMessage("Step is required.");

            RuleFor(x => x.Index)
                .GreaterThanOrEqualTo(0).WithMessage("Index can't be negative.");
        }
    }
}
