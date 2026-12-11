using MediatR;
using TasksManager.API.Extensions;
using TasksManager.API.Interfaces;

namespace TasksManager.API.Features.AdminUsers.CreateUser
{
    public class CreateUserEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/admin/users", async (CreateUserCommand command, IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(command, ct);
                return result.ToApiResult();
            })
            .WithName("AdminCreateUser")
            .WithTags("AdminUsers")
            .RequireAuthorization();
        }
    }
}
