using TasksManager.API.Extensions;
using TasksManager.API.Interfaces;
using MediatR;

namespace TasksManager.API.Features.AdminHttpRequestLogs.GetHttpRequestLogsPaged
{
    public class GetHttpRequestLogsPagedEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/admin/http-request-logs", async ([AsParameters] GetHttpRequestLogsPagedQuery query, IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(query, ct);
                return result.ToApiResult();
            })
            .WithName("AdminGetHttpRequestLogsPaged")
            .WithTags("AdminHttpRequestLogs")
            .RequireAuthorization();
        }
    }
}
