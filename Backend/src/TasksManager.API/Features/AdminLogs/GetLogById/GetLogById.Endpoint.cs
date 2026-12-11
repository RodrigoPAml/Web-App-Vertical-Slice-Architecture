using TasksManager.API.Extensions;
using TasksManager.API.Interfaces;
using MediatR;

namespace TasksManager.API.Features.AdminLogs.GetLogById
{
    public class GetLogByIdEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/admin/logs/{id:long}", async (long id, IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(new GetLogByIdQuery { Id = id }, ct);
                return result.ToApiResult();
            })
            .WithName("AdminGetLogById")
            .WithTags("AdminLogs")
            .RequireAuthorization();
        }
    }
}
