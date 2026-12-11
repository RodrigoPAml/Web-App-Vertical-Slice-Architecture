using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;

namespace TasksManager.API.Features.Tasks.MoveTask
{
    public class MoveTaskRepository(TasksManagerDbContext db)
    {
        // Tracked on purpose: the handler changes its step and calls SaveAsync.
        public Task<TaskItem> GetTaskAsync(long boardId, long taskId, CancellationToken ct) =>
            db.Tasks
                .Include(t => t.Step)
                .FirstOrDefaultAsync(t => t.Id == taskId && t.BoardId == boardId && !t.Deleted && !t.Board.Deleted, ct);

        public Task<BoardStep> GetStepAsync(long boardId, long stepId, CancellationToken ct) =>
            db.BoardSteps
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == stepId && s.BoardId == boardId && !s.Deleted, ct);

        // Tracked on purpose: the handler renumbers their positions and calls SaveAsync.
        public Task<List<TaskItem>> GetStepTasksAsync(long stepId, long exceptTaskId, CancellationToken ct) =>
            db.Tasks
                .Where(t => t.StepId == stepId && t.Id != exceptTaskId && !t.Deleted)
                .OrderBy(t => t.Position).ThenBy(t => t.CreatedAt)
                .ToListAsync(ct);

        public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
    }
}
