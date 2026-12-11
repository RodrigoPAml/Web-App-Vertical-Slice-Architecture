using MediatR;
using TasksManager.API.Services;
using TasksManager.Database.Enums;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Boards.GetBoardAccess
{
    public class GetBoardAccessHandler(GetBoardAccessRepository repository, UserContext userContext)
        : IRequestHandler<GetBoardAccessQuery, Response<List<BoardAccessResponse>>>
    {
        public async Task<Response<List<BoardAccessResponse>>> Handle(GetBoardAccessQuery request, CancellationToken ct)
        {
            // Only someone who can edit the board manages who else can use it.
            if (!await userContext.IsValidUser() || await userContext.GetBoardAccessAsync(request.BoardId) != BoardAccessLevelEnum.Write)
                return Response<List<BoardAccessResponse>>.Error("Not allowed.", 403);

            return await repository.GetAllAsync(request.BoardId, ct);
        }
    }
}
