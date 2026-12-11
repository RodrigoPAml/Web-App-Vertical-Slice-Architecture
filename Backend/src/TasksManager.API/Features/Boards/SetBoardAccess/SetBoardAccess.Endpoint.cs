using MediatR;
using TasksManager.API.Extensions;
using TasksManager.API.Interfaces;

namespace TasksManager.API.Features.Boards.SetBoardAccess
{
    public class SetBoardAccessEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPut("/boards/{boardId:long}/access/{userId:guid}", async (long boardId, Guid userId, SetBoardAccessCommand command, IMediator mediator, CancellationToken ct) =>
            {
                command.BoardId = boardId;
                command.UserId = userId;
                var result = await mediator.Send(command, ct);
                return result.ToApiResult();
            })
            .WithName("SetBoardAccess")
            .WithTags("Boards")
            .RequireAuthorization();
        }
    }
}
