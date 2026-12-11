using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;

namespace TasksManager.API.Features.Tasks.DeleteTask
{
    public class DeleteTaskRepository(TasksManagerDbContext db)
    {
        public Task<TaskItem> GetTaskAsync(long boardId, long taskId, CancellationToken ct) =>
            db.Tasks.FirstOrDefaultAsync(t => t.Id == taskId && t.BoardId == boardId && !t.Deleted && !t.Board.Deleted, ct);

        public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
    }
}
