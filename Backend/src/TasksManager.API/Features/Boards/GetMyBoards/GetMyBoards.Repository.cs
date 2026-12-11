using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;

namespace TasksManager.API.Features.Boards.GetMyBoards
{
    public class GetMyBoardsRepository(TasksManagerDbContext db)
    {
        /// <summary>Boards the user was granted access to.</summary>
        public Task<List<BoardOptionResponse>> GetByUserAsync(Guid userId, CancellationToken ct) =>
            db.UserBoards
                .AsNoTracking()
                .Where(ub => ub.UserId == userId && !ub.Board.Deleted)
                .OrderBy(ub => ub.Board.Name)
                .Select(ub => new BoardOptionResponse
                {
                    Id = ub.Board.Id,
                    Name = ub.Board.Name,
                    Description = ub.Board.Description,
                    AccessLevel = (Database.Enums.BoardAccessLevelEnum)ub.AccessLevel,
                    TaskCount = ub.Board.Tasks.Count(t => !t.Deleted),
                })
                .ToListAsync(ct);

        /// <summary>Every board (admin).</summary>
        public Task<List<BoardOptionResponse>> GetAllAsync(CancellationToken ct) =>
            db.Boards
                .AsNoTracking()
                .Where(b => !b.Deleted)
                .OrderBy(b => b.Name)
                .Select(b => new BoardOptionResponse
                {
                    Id = b.Id,
                    Name = b.Name,
                    Description = b.Description,
                    AccessLevel = Database.Enums.BoardAccessLevelEnum.Write,
                    TaskCount = b.Tasks.Count(t => !t.Deleted),
                })
                .ToListAsync(ct);
    }
}
