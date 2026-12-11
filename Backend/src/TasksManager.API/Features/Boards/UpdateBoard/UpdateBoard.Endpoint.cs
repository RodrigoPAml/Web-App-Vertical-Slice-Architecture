using MediatR;
using TasksManager.API.Extensions;
using TasksManager.API.Interfaces;

namespace TasksManager.API.Features.Boards.UpdateBoard
{
    public class UpdateBoardEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPut("/boards/{boardId:long}", async (long boardId, UpdateBoardCommand command, IMediator mediator, CancellationToken ct) =>
            {
                command.BoardId = boardId;
                var result = await mediator.Send(command, ct);
                return result.ToApiResult();
            })
            .WithName("UpdateBoard")
            .WithTags("Boards")
            .RequireAuthorization();
        }
    }
}
