using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;

namespace TasksManager.API.Features.Boards.CreateStep
{
    public class CreateStepRepository(TasksManagerDbContext db)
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

        /// <summary>Adds the step at the end of the board.</summary>
        public async Task<BoardStep> AddAsync(long boardId, string name, Guid userId, CancellationToken ct)
        {
            var lastOrder = await db.BoardSteps
                .Where(s => s.BoardId == boardId && !s.Deleted)
                .Select(s => (int?)s.Order)
                .MaxAsync(ct) ?? 0;

            var now = DateTime.UtcNow;
            var step = new BoardStep
            {
                BoardId = boardId,
                Name = name,
                Order = lastOrder + 1,
                CreatedAt = now,
                CreatedBy = userId,
                UpdatedAt = now,
                UpdatedBy = userId,
            };

            db.BoardSteps.Add(step);
            await db.SaveChangesAsync(ct);
            return step;
        }
    }
}
