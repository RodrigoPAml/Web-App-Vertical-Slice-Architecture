using MediatR;
using TasksManager.API.Services;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Boards.GetMyBoards
{
    public class GetMyBoardsHandler(GetMyBoardsRepository repository, UserContext userContext)
        : IRequestHandler<GetMyBoardsQuery, Response<List<BoardOptionResponse>>>
    {
        public async Task<Response<List<BoardOptionResponse>>> Handle(GetMyBoardsQuery request, CancellationToken ct)
        {
            if (!await userContext.IsValidUser())
                return Response<List<BoardOptionResponse>>.Error("Not allowed.", 403);

            var boards = await userContext.IsAdmin()
                ? await repository.GetAllAsync(ct)
                : await repository.GetByUserAsync(userContext.UserId.Value, ct);

            return boards;
        }
    }
}
