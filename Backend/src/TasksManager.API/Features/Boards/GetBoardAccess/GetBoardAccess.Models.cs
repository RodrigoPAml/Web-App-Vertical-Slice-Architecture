using MediatR;
using TasksManager.Database.Enums;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Boards.GetBoardAccess
{
    public class GetBoardAccessQuery : IRequest<Response<List<BoardAccessResponse>>>
    {
        public long BoardId { get; set; }
    }

    // Every active user in the system, with the access level they were explicitly given on this board.
    public class BoardAccessResponse
    {
        public Guid UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public UserProfileEnum Profile { get; set; }

        // Null = no access granted (an admin still edits the board, but is not a member).
        public BoardAccessLevelEnum? AccessLevel { get; set; }
    }
}
