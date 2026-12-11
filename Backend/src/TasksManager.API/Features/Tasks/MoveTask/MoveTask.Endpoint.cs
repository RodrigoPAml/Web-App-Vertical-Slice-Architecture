using MediatR;
using TasksManager.API.Extensions;
using TasksManager.API.Interfaces;

namespace TasksManager.API.Features.Tasks.MoveTask
{
    public class MoveTaskEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPut("/boards/{boardId:long}/tasks/{taskId:long}/step", async (long boardId, long taskId, MoveTaskCommand command, IMediator mediator, CancellationToken ct) =>
            {
                command.BoardId = boardId;
                command.TaskId = taskId;
                var result = await mediator.Send(command, ct);
                return result.ToApiResult();
            })
            .WithName("MoveTask")
            .WithTags("Tasks")
            .RequireAuthorization();
        }
    }
}
