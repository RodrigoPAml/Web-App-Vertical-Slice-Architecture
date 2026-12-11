using MediatR;
using TasksManager.API.Extensions;
using TasksManager.API.Interfaces;

namespace TasksManager.API.Features.Tasks.CreateTask
{
    public class CreateTaskEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/boards/{boardId:long}/tasks", async (long boardId, CreateTaskCommand command, IMediator mediator, CancellationToken ct) =>
            {
                command.BoardId = boardId;
                var result = await mediator.Send(command, ct);
                return result.ToApiResult();
            })
            .WithName("CreateTask")
            .WithTags("Tasks")
            .RequireAuthorization();
        }
    }
}
