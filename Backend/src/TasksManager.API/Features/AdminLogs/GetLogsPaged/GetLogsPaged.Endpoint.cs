using TasksManager.API.Extensions;
using TasksManager.API.Interfaces;
using MediatR;

namespace TasksManager.API.Features.AdminLogs.GetLogsPaged
{
    public class GetLogsPagedEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/admin/logs", async ([AsParameters] GetLogsPagedQuery query, IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(query, ct);
                return result.ToApiResult();
            })
            .WithName("AdminGetLogsPaged")
            .WithTags("AdminLogs")
            .RequireAuthorization();
        }
    }
}
