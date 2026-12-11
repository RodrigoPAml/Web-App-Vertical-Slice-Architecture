using FluentValidation;

namespace TasksManager.API.Features.AdminLogs.GetLogById
{
    public class GetLogByIdValidator : AbstractValidator<GetLogByIdQuery>
    {
        public GetLogByIdValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid log.");
        }
    }
}
