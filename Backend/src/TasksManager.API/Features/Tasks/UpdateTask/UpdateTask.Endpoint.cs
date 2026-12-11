using MediatR;
using TasksManager.API.Extensions;
using TasksManager.API.Interfaces;

namespace TasksManager.API.Features.Tasks.UpdateTask
{
    public class UpdateTaskEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPut("/boards/{boardId:long}/tasks/{taskId:long}", async (long boardId, long taskId, UpdateTaskCommand command, IMediator mediator, CancellationToken ct) =>
            {
                command.BoardId = boardId;
                command.TaskId = taskId;
                var result = await mediator.Send(command, ct);
                return result.ToApiResult();
            })
            .WithName("UpdateTask")
            .WithTags("Tasks")
            .RequireAuthorization();
        }
    }
}
