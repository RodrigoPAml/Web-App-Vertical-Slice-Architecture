using MediatR;
using TasksManager.API.Interfaces;
using TasksManager.API.Extensions;

namespace TasksManager.API.Features.Authentication.Me
{
    public class MeEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/auth/me", async (IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(new MeQuery(), ct);
                return result.ToApiResult();
            })
            .WithName("Me")
            .WithTags("Authentication")
            .RequireAuthorization();
        }
    }
}
