using FluentValidation;

namespace TasksManager.API.Features.Boards.ReorderSteps
{
    public class ReorderStepsValidator : AbstractValidator<ReorderStepsCommand>
    {
        public ReorderStepsValidator()
        {
            RuleFor(x => x.StepIds)
                .NotNull().WithMessage("Step ids are required.")
                .Must(ids => ids == null || ids.Count == ids.Distinct().Count()).WithMessage("Step ids must be unique.")
                .Must(ids => ids == null || ids.Count <= 200).WithMessage("Too many steps.");
        }
    }
}
