using MediatR;
using TasksManager.API.Extensions;
using TasksManager.API.Interfaces;

namespace TasksManager.API.Features.Boards.CreateStep
{
    public class CreateStepEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/boards/{boardId:long}/steps", async (long boardId, CreateStepCommand command, IMediator mediator, CancellationToken ct) =>
            {
                command.BoardId = boardId;
                var result = await mediator.Send(command, ct);
                return result.ToApiResult();
            })
            .WithName("CreateStep")
            .WithTags("Boards")
            .RequireAuthorization();
        }
    }
}
