using MediatR;
using TasksManager.API.Extensions;
using TasksManager.API.Interfaces;

namespace TasksManager.API.Features.Boards.UpdateStep
{
    public class UpdateStepEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPut("/boards/{boardId:long}/steps/{stepId:long}", async (long boardId, long stepId, UpdateStepCommand command, IMediator mediator, CancellationToken ct) =>
            {
                command.BoardId = boardId;
                command.StepId = stepId;
                var result = await mediator.Send(command, ct);
                return result.ToApiResult();
            })
            .WithName("UpdateStep")
            .WithTags("Boards")
            .RequireAuthorization();
        }
    }
}
