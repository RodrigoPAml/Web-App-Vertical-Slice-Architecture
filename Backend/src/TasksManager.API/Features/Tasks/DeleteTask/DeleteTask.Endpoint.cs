using MediatR;
using TasksManager.API.Extensions;
using TasksManager.API.Interfaces;

namespace TasksManager.API.Features.Tasks.DeleteTask
{
    public class DeleteTaskEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapDelete("/boards/{boardId:long}/tasks/{taskId:long}", async (long boardId, long taskId, IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(new DeleteTaskCommand { BoardId = boardId, TaskId = taskId }, ct);
                return result.ToApiResult();
            })
            .WithName("DeleteTask")
            .WithTags("Tasks")
            .RequireAuthorization();
        }
    }
}
