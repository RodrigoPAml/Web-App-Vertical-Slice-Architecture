using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Enums;

namespace TasksManager.API.Services
{
    public class UserContext(IHttpContextAccessor accessor, TasksManagerDbContext db)
    {
        public Guid? UserId { get; } = ParseGuid(accessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier) ?? accessor.HttpContext?.User?.FindFirstValue(JwtRegisteredClaimNames.Sub));
        public string Name { get; } = accessor.HttpContext?.User?.FindFirstValue(JwtRegisteredClaimNames.Name) ?? accessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Name);
        public string Email { get; } = accessor.HttpContext?.User?.FindFirstValue(JwtRegisteredClaimNames.Email) ?? accessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Email);

        public async Task<bool> IsValidUser()
        {
            if (UserId == null)
                return false;

            return await db.Users.AnyAsync(x => x.Id == UserId && x.Active && !x.Deleted);
        }

        public async Task<bool> IsAdmin()
        {
            if (UserId == null)
                return false;

            return await db.Users.AnyAsync(x =>
                x.Id == UserId &&
                x.Active &&
                !x.Deleted &&
                x.Profile == (int)UserProfileEnum.Admin);
        }

        /// <summary>
        /// Access level of the current user on a board, or null when there is none.
        /// Admins have write access to every existing board.
        /// </summary>
        public async Task<BoardAccessLevelEnum?> GetBoardAccessAsync(long boardId)
        {
            if (UserId == null)
                return null;

            if (await IsAdmin())
                return await db.Boards.AnyAsync(b => b.Id == boardId && !b.Deleted)
                    ? BoardAccessLevelEnum.Write
                    : null;

            var level = await db.UserBoards
                .Where(ub => ub.UserId == UserId && ub.BoardId == boardId && !ub.Board.Deleted && ub.User.Active && !ub.User.Deleted)
                .Select(ub => (int?)ub.AccessLevel)
                .FirstOrDefaultAsync();

            return level.HasValue ? (BoardAccessLevelEnum)level.Value : null;
        }

        private static Guid? ParseGuid(string value) => Guid.TryParse(value, out var id) ? id : null;
    }
}
