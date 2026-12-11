using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;

namespace TasksManager.API.Features.Boards.GetBoardTasks
{
    public class GetBoardTasksRepository(TasksManagerDbContext db)
    {
        public Task<Board> GetBoardWithTasksAsync(long boardId, CancellationToken ct) =>
            db.Boards
                .AsNoTracking()
                .AsSplitQuery()
                .Include(b => b.BoardSteps.Where(s => !s.Deleted).OrderBy(s => s.Order))
                    .ThenInclude(s => s.Tasks.Where(t => !t.Deleted).OrderBy(t => t.Position).ThenBy(t => t.CreatedAt))
                        .ThenInclude(t => t.Assignee)
                .FirstOrDefaultAsync(b => b.Id == boardId && !b.Deleted, ct);
    }
}
