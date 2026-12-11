using FluentValidation;

namespace TasksManager.API.Features.Dashboard.GetMyDashboard
{
    // No input to validate: the user comes from the authenticated token.
    public class GetMyDashboardValidator : AbstractValidator<GetMyDashboardQuery>
    {
    }
}
