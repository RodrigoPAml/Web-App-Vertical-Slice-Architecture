using MediatR;
using TasksManager.API.Extensions;
using TasksManager.API.Interfaces;

namespace TasksManager.API.Features.Boards.GetBoardAccess
{
    public class GetBoardAccessEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/boards/{boardId:long}/access", async (long boardId, IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(new GetBoardAccessQuery { BoardId = boardId }, ct);
                return result.ToApiResult();
            })
            .WithName("GetBoardAccess")
            .WithTags("Boards")
            .RequireAuthorization();
        }
    }
}
