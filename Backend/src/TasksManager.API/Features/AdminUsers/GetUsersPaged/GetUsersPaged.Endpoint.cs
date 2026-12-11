using MediatR;
using TasksManager.API.Extensions;
using TasksManager.API.Interfaces;

namespace TasksManager.API.Features.AdminUsers.GetUsersPaged
{
    public class GetUsersPagedEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/admin/users", async ([AsParameters] GetUsersPagedQuery query, IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(query, ct);
                return result.ToApiResult();
            })
            .WithName("AdminGetUsersPaged")
            .WithTags("AdminUsers")
            .RequireAuthorization();
        }
    }
}
