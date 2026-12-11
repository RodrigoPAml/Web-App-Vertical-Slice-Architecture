using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Enums;

namespace TasksManager.API.Features.Boards.GetBoardAccess
{
    public class GetBoardAccessRepository(TasksManagerDbContext db)
    {
        public Task<List<BoardAccessResponse>> GetAllAsync(long boardId, CancellationToken ct) =>
            db.Users
                .AsNoTracking()
                .Where(u => u.Active && !u.Deleted)
                .OrderBy(u => u.Name)
                .Select(u => new BoardAccessResponse
                {
                    UserId = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    Profile = (UserProfileEnum)u.Profile,
                    AccessLevel = u.UserBoards
                        .Where(ub => ub.BoardId == boardId)
                        .Select(ub => (BoardAccessLevelEnum?)ub.AccessLevel)
                        .FirstOrDefault(),
                })
                .ToListAsync(ct);
    }
}
