using MediatR;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Boards.GetBoardMembers
{
    public class GetBoardMembersQuery : IRequest<Response<List<BoardMemberResponse>>>
    {
        public long BoardId { get; set; }
    }

    // A user who can see the board (admins always can), so it can be picked as a task assignee.
    public class BoardMemberResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }
}
