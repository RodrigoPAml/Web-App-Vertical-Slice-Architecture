using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;

namespace TasksManager.API.Features.AdminUsers.GetUsersPaged
{
    public class GetUsersPagedRepository(TasksManagerDbContext db)
    {
        public async Task<(List<(User User, int BoardCount)> Items, int Total)> GetPagedAsync(GetUsersPagedQuery q, CancellationToken ct)
        {
            var query = db.Users
                .AsNoTracking()
                .Where(u => !u.Deleted);

            if (!string.IsNullOrWhiteSpace(q.Search))
            {
                var s = q.Search.Trim().ToLower();
                query = query.Where(u => u.Name.ToLower().Contains(s) || u.Email.ToLower().Contains(s));
            }

            if (q.Active.HasValue)
                query = query.Where(u => u.Active == q.Active.Value);

            if (q.Profile.HasValue)
                query = query.Where(u => u.Profile == (int)q.Profile.Value);

            query = q.Sort switch
            {
                AdminUserSortEnum.NameDesc  => query.OrderByDescending(u => u.Name),
                AdminUserSortEnum.EmailAsc  => query.OrderBy(u => u.Email),
                AdminUserSortEnum.EmailDesc => query.OrderByDescending(u => u.Email),
                _                           => query.OrderBy(u => u.Name),
            };

            var total = await query.CountAsync(ct);
            var rows = await query
                .Skip((q.Page - 1) * q.PageSize)
                .Take(q.PageSize)
                .Select(u => new { User = u, BoardCount = u.UserBoards.Count(ub => !ub.Board.Deleted) })
                .ToListAsync(ct);

            return (rows.Select(r => (r.User, r.BoardCount)).ToList(), total);
        }

        public Task<Dictionary<Guid, string>> GetUserNamesAsync(IEnumerable<Guid> ids, CancellationToken ct) =>
            db.Users
                .AsNoTracking()
                .Where(u => ids.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.Name, ct);
    }
}
