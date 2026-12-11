using MediatR;
using TasksManager.API.Extensions;
using TasksManager.API.Interfaces;

namespace TasksManager.API.Features.AdminUsers.UpdateUser
{
    public class UpdateUserEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPut("/admin/users/{id:guid}", async (Guid id, UpdateUserCommand command, IMediator mediator, CancellationToken ct) =>
            {
                command.Id = id;
                var result = await mediator.Send(command, ct);
                return result.ToApiResult();
            })
            .WithName("AdminUpdateUser")
            .WithTags("AdminUsers")
            .RequireAuthorization();
        }
    }
}
