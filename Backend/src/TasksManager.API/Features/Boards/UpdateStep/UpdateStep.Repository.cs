using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;

namespace TasksManager.API.Features.Boards.UpdateStep
{
    public class UpdateStepRepository(TasksManagerDbContext db)
    {
        public Task<Board> GetBoardAsync(long boardId, CancellationToken ct) =>
            db.Boards.AsNoTracking().FirstOrDefaultAsync(b => b.Id == boardId && !b.Deleted, ct);

        public Task<List<string>> GetStepNamesAsync(long boardId, CancellationToken ct) =>
            db.BoardSteps
                .AsNoTracking()
                .Where(s => s.BoardId == boardId && !s.Deleted)
                .OrderBy(s => s.Order)
                .Select(s => s.Name)
                .ToListAsync(ct);

        // Tracked on purpose: the handler renames it and calls SaveAsync.
        public Task<BoardStep> GetStepAsync(long boardId, long stepId, CancellationToken ct) =>
            db.BoardSteps.FirstOrDefaultAsync(s => s.Id == stepId && s.BoardId == boardId && !s.Deleted, ct);

        public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
    }
}
