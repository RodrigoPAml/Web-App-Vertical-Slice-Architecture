using FluentValidation;

namespace TasksManager.API.Features.AdminUsers.GetUsersPaged
{
    public class GetUsersPagedValidator : AbstractValidator<GetUsersPagedQuery>
    {
        public GetUsersPagedValidator()
        {
            RuleFor(x => x.Search)
                .MaximumLength(100).WithMessage("Search must be at most 100 characters.");

            RuleFor(x => x.Page)
                .GreaterThan(0).WithMessage("Invalid page.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100).WithMessage("Page size must be between 1 and 100.");

            RuleFor(x => x.Profile)
                .IsInEnum().When(x => x.Profile.HasValue).WithMessage("Invalid profile.");

            RuleFor(x => x.Sort)
                .IsInEnum().WithMessage("Invalid sort order.");
        }
    }
}
