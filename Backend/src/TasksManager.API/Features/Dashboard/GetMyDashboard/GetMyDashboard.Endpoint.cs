using MediatR;
using TasksManager.API.Extensions;
using TasksManager.API.Interfaces;

namespace TasksManager.API.Features.Dashboard.GetMyDashboard
{
    public class GetMyDashboardEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/dashboard", async (IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(new GetMyDashboardQuery(), ct);
                return result.ToApiResult();
            })
            .WithName("GetMyDashboard")
            .WithTags("Dashboard")
            .RequireAuthorization();
        }
    }
}
