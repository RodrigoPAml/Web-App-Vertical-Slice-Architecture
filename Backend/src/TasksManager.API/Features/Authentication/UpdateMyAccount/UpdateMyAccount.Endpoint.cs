using MediatR;
using TasksManager.API.Extensions;
using TasksManager.API.Interfaces;

namespace TasksManager.API.Features.Authentication.UpdateMyAccount
{
    public class UpdateMyAccountEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPut("/auth/me", async (UpdateMyAccountCommand command, IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(command, ct);
                return result.ToApiResult();
            })
            .WithName("UpdateMyAccount")
            .WithTags("Authentication")
            .RequireAuthorization();
        }
    }
}
