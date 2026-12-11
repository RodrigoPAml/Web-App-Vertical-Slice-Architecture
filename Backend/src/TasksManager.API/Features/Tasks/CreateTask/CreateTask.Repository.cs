using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;
using TasksManager.Database.Enums;

namespace TasksManager.API.Features.Tasks.CreateTask
{
    public class CreateTaskRepository(TasksManagerDbContext db)
    {
        public Task<BoardStep> GetStepAsync(long boardId, long stepId, CancellationToken ct) =>
            db.BoardSteps
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == stepId && s.BoardId == boardId && !s.Deleted && !s.Board.Deleted, ct);

        public Task<User> GetAssignableUserAsync(long boardId, Guid userId, bool includeAdmins, CancellationToken ct) =>
            db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId && u.Active && !u.Deleted &&
                    u.UserBoards.Any(ub => ub.BoardId == boardId) &&
                    (includeAdmins || u.Profile != (int)UserProfileEnum.Admin), ct);

        public async Task<TaskItem> AddAsync(long boardId, long stepId, string title, string description, Guid? assigneeId, DateOnly? dueDate, Guid userId, CancellationToken ct)
        {
            var lastPosition = await db.Tasks
                .Where(t => t.StepId == stepId && !t.Deleted)
                .Select(t => (int?)t.Position)
                .MaxAsync(ct) ?? 0;

            var now = DateTime.UtcNow;
            var task = new TaskItem
            {
                BoardId = boardId,
                StepId = stepId,
                Position = lastPosition + 1,
                Title = title,
                Description = description,
                AssigneeId = assigneeId,
                DueDate = dueDate,
                CreatedAt = now,
                CreatedBy = userId,
                UpdatedAt = now,
                UpdatedBy = userId,
            };

            db.Tasks.Add(task);
            await db.SaveChangesAsync(ct);
            return task;
        }
    }
}
