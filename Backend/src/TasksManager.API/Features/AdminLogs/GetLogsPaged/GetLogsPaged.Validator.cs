using FluentValidation;

namespace TasksManager.API.Features.AdminLogs.GetLogsPaged
{
    public class GetLogsPagedValidator : AbstractValidator<GetLogsPagedQuery>
    {
        public GetLogsPagedValidator()
        {
            RuleFor(x => x.Search)
                .MaximumLength(200).WithMessage("Search must be at most 200 characters.");

            RuleFor(x => x.Page)
                .GreaterThan(0).WithMessage("Invalid page.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100).WithMessage("Page size must be between 1 and 100.");

            RuleFor(x => x.Severity)
                .IsInEnum().When(x => x.Severity.HasValue).WithMessage("Invalid severity.");

            RuleFor(x => x.Type)
                .IsInEnum().When(x => x.Type.HasValue).WithMessage("Invalid type.");

            RuleFor(x => x.SubType)
                .IsInEnum().When(x => x.SubType.HasValue).WithMessage("Invalid subtype.");

            RuleFor(x => x.ResponsibleId)
                .NotEqual(Guid.Empty).When(x => x.ResponsibleId.HasValue).WithMessage("Invalid responsible user.");

            RuleFor(x => x.AffectedUserId)
                .NotEqual(Guid.Empty).When(x => x.AffectedUserId.HasValue).WithMessage("Invalid affected user.");

            RuleFor(x => x.AffectedBoardId)
                .GreaterThan(0).When(x => x.AffectedBoardId.HasValue).WithMessage("Invalid board.");

            RuleFor(x => x.AffectedTaskId)
                .GreaterThan(0).When(x => x.AffectedTaskId.HasValue).WithMessage("Invalid task.");

            RuleFor(x => x)
                .Must(x => !x.CreatedFrom.HasValue || !x.CreatedTo.HasValue || x.CreatedFrom <= x.CreatedTo)
                .WithMessage("The start date cannot be later than the end date.");

            RuleFor(x => x.Sort)
                .IsInEnum().WithMessage("Invalid sort order.");
        }
    }
}
