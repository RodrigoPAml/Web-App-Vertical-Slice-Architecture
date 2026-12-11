using FluentValidation;

namespace TasksManager.API.Features.AdminHttpRequestLogs.GetHttpRequestLogsPaged
{
    public class GetHttpRequestLogsPagedValidator : AbstractValidator<GetHttpRequestLogsPagedQuery>
    {
        public GetHttpRequestLogsPagedValidator()
        {
            RuleFor(x => x.Search)
                .MaximumLength(200).WithMessage("Search must be at most 200 characters.");

            RuleFor(x => x.Page)
                .GreaterThan(0).WithMessage("Invalid page.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100).WithMessage("Page size must be between 1 and 100.");

            RuleFor(x => x.Method)
                .MaximumLength(10).WithMessage("Invalid method.");

            RuleFor(x => x.StatusCode)
                .InclusiveBetween(100, 599).When(x => x.StatusCode.HasValue).WithMessage("Invalid status code.");

            RuleFor(x => x.UserId)
                .NotEqual(Guid.Empty).When(x => x.UserId.HasValue).WithMessage("Invalid user.");

            RuleFor(x => x)
                .Must(x => !x.CreatedFrom.HasValue || !x.CreatedTo.HasValue || x.CreatedFrom <= x.CreatedTo)
                .WithMessage("The start date cannot be later than the end date.");

            RuleFor(x => x.Sort)
                .IsInEnum().WithMessage("Invalid sort order.");
        }
    }
}
