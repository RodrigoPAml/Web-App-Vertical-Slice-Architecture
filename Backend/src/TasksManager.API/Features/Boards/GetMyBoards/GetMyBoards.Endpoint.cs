using MediatR;
using TasksManager.API.Extensions;
using TasksManager.API.Interfaces;

namespace TasksManager.API.Features.Boards.GetMyBoards
{
    public class GetMyBoardsEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("/boards", async (IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(new GetMyBoardsQuery(), ct);
                return result.ToApiResult();
            })
            .WithName("GetMyBoards")
            .WithTags("Boards")
            .RequireAuthorization();
        }
    }
}
