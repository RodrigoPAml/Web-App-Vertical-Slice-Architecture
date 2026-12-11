using MediatR;
using TasksManager.API.Extensions;
using TasksManager.API.Interfaces;

namespace TasksManager.API.Features.Boards.DeleteStep
{
    public class DeleteStepEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapDelete("/boards/{boardId:long}/steps/{stepId:long}", async (long boardId, long stepId, IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(new DeleteStepCommand { BoardId = boardId, StepId = stepId }, ct);
                return result.ToApiResult();
            })
            .WithName("DeleteStep")
            .WithTags("Boards")
            .RequireAuthorization();
        }
    }
}
