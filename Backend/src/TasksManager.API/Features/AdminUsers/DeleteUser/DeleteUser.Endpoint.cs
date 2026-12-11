using MediatR;
using TasksManager.API.Extensions;
using TasksManager.API.Interfaces;

namespace TasksManager.API.Features.AdminUsers.DeleteUser
{
    public class DeleteUserEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapDelete("/admin/users/{id:guid}", async (Guid id, IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(new DeleteUserCommand { Id = id }, ct);
                return result.ToApiResult();
            })
            .WithName("AdminDeleteUser")
            .WithTags("AdminUsers")
            .RequireAuthorization();
        }
    }
}
