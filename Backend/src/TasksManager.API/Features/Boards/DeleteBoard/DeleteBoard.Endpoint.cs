using MediatR;
using TasksManager.API.Extensions;
using TasksManager.API.Interfaces;

namespace TasksManager.API.Features.Boards.DeleteBoard
{
    public class DeleteBoardEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapDelete("/boards/{boardId:long}", async (long boardId, IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(new DeleteBoardCommand { BoardId = boardId }, ct);
                return result.ToApiResult();
            })
            .WithName("DeleteBoard")
            .WithTags("Boards")
            .RequireAuthorization();
        }
    }
}
