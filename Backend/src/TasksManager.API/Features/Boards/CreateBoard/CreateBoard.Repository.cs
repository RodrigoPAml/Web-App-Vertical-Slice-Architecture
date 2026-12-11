using TasksManager.Database.Context;
using TasksManager.Database.Entities;
using TasksManager.Database.Enums;

namespace TasksManager.API.Features.Boards.CreateBoard
{
    public class CreateBoardRepository(TasksManagerDbContext db)
    {
        /// <summary>Creates the board, its steps and the creator's write access in a single save (one transaction).</summary>
        public async Task<Board> CreateAsync(Guid userId, string name, string description, IReadOnlyList<string> stepNames, CancellationToken ct)
        {
            var now = DateTime.UtcNow;

            var board = new Board
            {
                Name = name,
                Description = description,
                CreatedAt = now,
                CreatedBy = userId,
                UpdatedAt = now,
                UpdatedBy = userId,
            };

            for (var i = 0; i < stepNames.Count; i++)
            {
                board.BoardSteps.Add(new BoardStep
                {
                    Name = stepNames[i],
                    Order = i + 1,
                    CreatedAt = now,
                    CreatedBy = userId,
                    UpdatedAt = now,
                    UpdatedBy = userId,
                });
            }

            board.UserBoards.Add(new UserBoard
            {
                UserId = userId,
                AccessLevel = (int)BoardAccessLevelEnum.Write,
                CreatedAt = now,
                CreatedBy = userId,
                UpdatedAt = now,
                UpdatedBy = userId,
            });

            db.Boards.Add(board);
            await db.SaveChangesAsync(ct);

            return board;
        }
    }
}
