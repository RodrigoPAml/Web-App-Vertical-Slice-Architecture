using MediatR;
using TasksManager.API.Extensions;
using TasksManager.API.Interfaces;

namespace TasksManager.API.Features.Boards.GetBoardMembers
{
    public class GetBoardMembersEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/boards/{boardId:long}/members", async (long boardId, IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(new GetBoardMembersQuery { BoardId = boardId }, ct);
                return result.ToApiResult();
            })
            .WithName("GetBoardMembers")
            .WithTags("Boards")
            .RequireAuthorization();
        }
    }
}
