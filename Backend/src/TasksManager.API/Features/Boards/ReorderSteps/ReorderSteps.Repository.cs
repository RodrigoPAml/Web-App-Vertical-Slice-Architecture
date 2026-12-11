using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;

namespace TasksManager.API.Features.Boards.ReorderSteps
{
    public class ReorderStepsRepository(TasksManagerDbContext db)
    {
        // A step's order can't go past this while it is being moved (see ApplyOrderAsync).
        private const int TemporaryOffset = 100_000;

        public Task<Board> GetBoardAsync(long boardId, CancellationToken ct) =>
            db.Boards.AsNoTracking().FirstOrDefaultAsync(b => b.Id == boardId && !b.Deleted, ct);

        // Tracked on purpose: ApplyOrderAsync changes them.
        public Task<List<BoardStep>> GetStepsAsync(long boardId, CancellationToken ct) =>
            db.BoardSteps.Where(s => s.BoardId == boardId && !s.Deleted).OrderBy(s => s.Order).ToListAsync(ct);

        /// <summary>
        /// Orders are unique per board and checked row by row, so steps can't swap in one pass:
        /// first move them all out of the way, then set the final order, in one transaction.
        /// </summary>
        public async Task ApplyOrderAsync(IReadOnlyList<BoardStep> steps, IReadOnlyList<long> orderedIds, Guid userId, CancellationToken ct)
        {
            await using var tx = await db.Database.BeginTransactionAsync(ct);

            foreach (var step in steps)
                step.Order += TemporaryOffset;
            await db.SaveChangesAsync(ct);

            var now = DateTime.UtcNow;
            for (var i = 0; i < orderedIds.Count; i++)
            {
                var step = steps.First(s => s.Id == orderedIds[i]);
                step.Order = i + 1;
                step.UpdatedAt = now;
                step.UpdatedBy = userId;
            }
            await db.SaveChangesAsync(ct);

            await tx.CommitAsync(ct);
        }
    }
}
