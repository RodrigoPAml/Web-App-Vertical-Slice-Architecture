using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;

namespace TasksManager.API.Features.Boards.DeleteBoard
{
    public class DeleteBoardRepository(TasksManagerDbContext db)
    {
        // Tracked on purpose: the handler soft-deletes it and calls SaveAsync.
        public Task<Board> GetBoardAsync(long boardId, CancellationToken ct) =>
            db.Boards.FirstOrDefaultAsync(b => b.Id == boardId && !b.Deleted, ct);

        public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
    }
}
