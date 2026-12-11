using MediatR;
using TasksManager.API.Extensions;
using TasksManager.API.Interfaces;

namespace TasksManager.API.Features.Boards.GetBoardTasks
{
    public class GetBoardTasksEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/boards/{boardId:long}/tasks", async (long boardId, IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(new GetBoardTasksQuery { BoardId = boardId }, ct);
                return result.ToApiResult();
            })
            .WithName("GetBoardTasks")
            .WithTags("Boards")
            .RequireAuthorization();
        }
    }
}
