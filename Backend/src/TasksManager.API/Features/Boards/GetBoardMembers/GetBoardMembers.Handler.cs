using MediatR;
using TasksManager.API.Services;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Boards.GetBoardMembers
{
    public class GetBoardMembersHandler(GetBoardMembersRepository repository, UserContext userContext)
        : IRequestHandler<GetBoardMembersQuery, Response<List<BoardMemberResponse>>>
    {
        public async Task<Response<List<BoardMemberResponse>>> Handle(GetBoardMembersQuery request, CancellationToken ct)
        {
            if (!await userContext.IsValidUser() || await userContext.GetBoardAccessAsync(request.BoardId) is null)
                return Response<List<BoardMemberResponse>>.Error("Not allowed.", 403);

            // Only users granted access to this board. Admins are listed only to other admins.
            return await repository.GetMembersAsync(request.BoardId, await userContext.IsAdmin(), ct);
        }
    }
}
