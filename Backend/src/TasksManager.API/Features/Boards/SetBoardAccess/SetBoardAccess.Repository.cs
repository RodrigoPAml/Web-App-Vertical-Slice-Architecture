using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;

namespace TasksManager.API.Features.Boards.SetBoardAccess
{
    public class SetBoardAccessRepository(TasksManagerDbContext db)
    {
        public Task<User> GetActiveUserAsync(Guid userId, CancellationToken ct) =>
            db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId && u.Active && !u.Deleted, ct);

        public Task<bool> BoardExistsAsync(long boardId, CancellationToken ct) =>
            db.Boards.AsNoTracking().AnyAsync(b => b.Id == boardId && !b.Deleted, ct);

        // Tracked on purpose: the handler changes or removes it, then calls SaveAsync.
        public Task<UserBoard> GetAccessAsync(long boardId, Guid userId, CancellationToken ct) =>
            db.UserBoards.FirstOrDefaultAsync(ub => ub.BoardId == boardId && ub.UserId == userId, ct);

        public void Add(UserBoard access) => db.UserBoards.Add(access);

        public void Remove(UserBoard access) => db.UserBoards.Remove(access);

        public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
    }
}
