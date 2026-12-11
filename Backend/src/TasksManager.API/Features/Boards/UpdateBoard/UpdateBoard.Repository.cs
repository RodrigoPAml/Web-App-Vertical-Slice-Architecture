using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;

namespace TasksManager.API.Features.Boards.UpdateBoard
{
    public class UpdateBoardRepository(TasksManagerDbContext db)
    {
        // Tracked on purpose: the handler changes it and calls SaveAsync.
        public Task<Board> GetBoardAsync(long boardId, CancellationToken ct) =>
            db.Boards.FirstOrDefaultAsync(b => b.Id == boardId && !b.Deleted, ct);

        public Task<List<string>> GetStepNamesAsync(long boardId, CancellationToken ct) =>
            db.BoardSteps
                .AsNoTracking()
                .Where(s => s.BoardId == boardId && !s.Deleted)
                .OrderBy(s => s.Order)
                .Select(s => s.Name)
                .ToListAsync(ct);

        public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
    }
}
