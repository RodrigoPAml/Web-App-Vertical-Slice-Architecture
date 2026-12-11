using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;
using TasksManager.Database.Enums;

namespace TasksManager.API.Features.Tasks.UpdateTask
{
    public class UpdateTaskRepository(TasksManagerDbContext db)
    {
        // Tracked on purpose: the handler changes it and calls SaveAsync.
        public Task<TaskItem> GetTaskAsync(long boardId, long taskId, CancellationToken ct) =>
            db.Tasks
                .Include(t => t.Assignee)
                .FirstOrDefaultAsync(t => t.Id == taskId && t.BoardId == boardId && !t.Deleted && !t.Board.Deleted, ct);

        /// <summary>The user, only when active and granted access to the board. Admins count only when the requester is an admin.</summary>
        public Task<User> GetAssignableUserAsync(long boardId, Guid userId, bool includeAdmins, CancellationToken ct) =>
            db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId && u.Active && !u.Deleted &&
                    u.UserBoards.Any(ub => ub.BoardId == boardId) &&
                    (includeAdmins || u.Profile != (int)UserProfileEnum.Admin), ct);

        public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
    }
}
