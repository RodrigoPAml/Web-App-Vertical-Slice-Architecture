using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;

namespace TasksManager.API.Features.Dashboard.GetMyDashboard
{
    public class GetMyDashboardRepository(TasksManagerDbContext db)
    {
        // Live tasks in the boards the user can see: every board for an admin, otherwise only the ones they were given access to.
        private IQueryable<TaskItem> Visible(Guid userId, bool isAdmin) =>
            db.Tasks
                .AsNoTracking()
                .Where(t => !t.Deleted && !t.Board.Deleted && !t.Step.Deleted)
                .Where(t => isAdmin || t.Board.UserBoards.Any(ub => ub.UserId == userId));

        public Task<int> CountTasksAsync(Guid userId, bool isAdmin, CancellationToken ct) =>
            Visible(userId, isAdmin).CountAsync(ct);

        /// <param name="stepNames">Lower-case step names to match.</param>
        public Task<int> CountInStepsAsync(Guid userId, bool isAdmin, IReadOnlyCollection<string> stepNames, CancellationToken ct) =>
            Visible(userId, isAdmin).CountAsync(t => stepNames.Contains(t.Step.Name.ToLower()), ct);

        public Task<int> CountBoardsAsync(Guid userId, bool isAdmin, CancellationToken ct) =>
            isAdmin
                ? db.Boards.CountAsync(b => !b.Deleted, ct)
                : db.UserBoards.CountAsync(ub => ub.UserId == userId && !ub.Board.Deleted, ct);

        public async Task<List<(string Name, int Order, int Count)>> GetCountByStepNameAsync(Guid userId, bool isAdmin, CancellationToken ct)
        {
            var rows = await Visible(userId, isAdmin)
                .GroupBy(t => t.Step.Name)
                .Select(g => new { Name = g.Key, Order = g.Min(t => t.Step.Order), Count = g.Count() })
                .ToListAsync(ct);

            return rows.Select(r => (r.Name, r.Order, r.Count)).ToList();
        }

        /// <summary>Tasks currently in a done step, last touched since <paramref name="since"/>.</summary>
        public Task<List<DateTime>> GetDoneUpdatedAtAsync(Guid userId, bool isAdmin, IReadOnlyCollection<string> doneNames, DateTime since, CancellationToken ct) =>
            Visible(userId, isAdmin)
                .Where(t => doneNames.Contains(t.Step.Name.ToLower()) && t.UpdatedAt >= since)
                .Select(t => t.UpdatedAt)
                .ToListAsync(ct);

        public async Task<List<DashboardSliceResponse>> GetOpenCountByBoardAsync(Guid userId, bool isAdmin, IReadOnlyCollection<string> doneNames, CancellationToken ct)
        {
            var rows = await Visible(userId, isAdmin)
                .Where(t => !doneNames.Contains(t.Step.Name.ToLower()))
                .GroupBy(t => t.Board.Name)
                .Select(g => new DashboardSliceResponse { Label = g.Key, Value = g.Count() })
                .ToListAsync(ct);

            return rows.OrderByDescending(r => r.Value).ThenBy(r => r.Label).Take(6).ToList();
        }

        public Task<List<DashboardTaskResponse>> GetRecentAsync(Guid userId, bool isAdmin, int take, CancellationToken ct) =>
            Visible(userId, isAdmin)
                .OrderByDescending(t => t.UpdatedAt)
                .Take(take)
                .Select(t => new DashboardTaskResponse
                {
                    Id = t.Id,
                    Title = t.Title,
                    BoardId = t.BoardId,
                    BoardName = t.Board.Name,
                    StepName = t.Step.Name,
                    UpdatedAt = t.UpdatedAt,
                })
                .ToListAsync(ct);
    }
}
