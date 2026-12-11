using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Enums;

namespace TasksManager.API.Features.Boards.GetBoardMembers
{
    public class GetBoardMembersRepository(TasksManagerDbContext db)
    {
        public Task<List<BoardMemberResponse>> GetMembersAsync(long boardId, bool includeAdmins, CancellationToken ct) =>
            db.Users
                .AsNoTracking()
                .Where(u => u.Active && !u.Deleted &&
                    u.UserBoards.Any(ub => ub.BoardId == boardId) &&
                    (includeAdmins || u.Profile != (int)UserProfileEnum.Admin))
                .OrderBy(u => u.Name)
                .Select(u => new BoardMemberResponse { Id = u.Id, Name = u.Name, Email = u.Email })
                .ToListAsync(ct);
    }
}
