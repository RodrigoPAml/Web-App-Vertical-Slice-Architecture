using MediatR;
using TasksManager.API.Extensions;
using TasksManager.API.Interfaces;

namespace TasksManager.API.Features.Boards.CreateBoard
{
    public class CreateBoardEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("/boards", async (CreateBoardCommand command, IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(command, ct);
                return result.ToApiResult();
            })
            .WithName("CreateBoard")
            .WithTags("Boards")
            .RequireAuthorization();
        }
    }
}
