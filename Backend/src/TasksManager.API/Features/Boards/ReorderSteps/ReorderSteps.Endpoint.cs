using MediatR;
using TasksManager.API.Extensions;
using TasksManager.API.Interfaces;

namespace TasksManager.API.Features.Boards.ReorderSteps
{
    public class ReorderStepsEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPut("/boards/{boardId:long}/steps/order", async (long boardId, ReorderStepsCommand command, IMediator mediator, CancellationToken ct) =>
            {
                command.BoardId = boardId;
                var result = await mediator.Send(command, ct);
                return result.ToApiResult();
            })
            .WithName("ReorderSteps")
            .WithTags("Boards")
            .RequireAuthorization();
        }
    }
}
