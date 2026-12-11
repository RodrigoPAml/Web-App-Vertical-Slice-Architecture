using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;

namespace TasksManager.API.Features.AdminLogs.GetLogsPaged
{
    public class GetLogsPagedRepository(TasksManagerDbContext db)
    {
        public async Task<(List<Log> Items, int Total)> GetPagedAsync(GetLogsPagedQuery q, CancellationToken ct)
        {
            var query = db.Logs
                .AsNoTracking()
                .Include(l => l.Responsible)
                .Include(l => l.AffectedUser)
                .Include(l => l.AffectedBoard)
                .Include(l => l.AffectedTask)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q.Search))
            {
                var s = q.Search.Trim().ToLower();
                query = query.Where(l => l.Message.ToLower().Contains(s));
            }

            if (q.Severity.HasValue)
                query = query.Where(l => l.Severity == (int)q.Severity.Value);

            if (q.Type.HasValue)
                query = query.Where(l => l.Type == (int)q.Type.Value);

            if (q.SubType.HasValue)
                query = query.Where(l => l.SubType == (int)q.SubType.Value);

            if (q.ResponsibleId.HasValue)
                query = query.Where(l => l.ResponsibleId == q.ResponsibleId.Value);

            if (q.AffectedUserId.HasValue)
                query = query.Where(l => l.AffectedUserId == q.AffectedUserId.Value);

            if (q.AffectedBoardId.HasValue)
                query = query.Where(l => l.AffectedBoardId == q.AffectedBoardId.Value);

            if (q.AffectedTaskId.HasValue)
                query = query.Where(l => l.AffectedTaskId == q.AffectedTaskId.Value);

            if (q.CreatedFrom.HasValue)
                query = query.Where(l => l.CreatedAt >= q.CreatedFrom.Value);

            if (q.CreatedTo.HasValue)
                query = query.Where(l => l.CreatedAt <= q.CreatedTo.Value);

            query = q.Sort switch
            {
                LogSortEnum.CreatedAtAsc => query.OrderBy(l => l.CreatedAt),
                _ => query.OrderByDescending(l => l.CreatedAt),
            };

            var total = await query.CountAsync(ct);
            var items = await query
                .Skip((q.Page - 1) * q.PageSize)
                .Take(q.PageSize)
                .ToListAsync(ct);

            return (items, total);
        }

        public Task<HashSet<long>> GetLogIdsWithDetailsAsync(IEnumerable<long> logIds, CancellationToken ct)
        {
            return db.LogDetails
                .AsNoTracking()
                .Where(ld => logIds.Contains(ld.LogId))
                .Select(ld => ld.LogId)
                .Distinct()
                .ToHashSetAsync(ct);
        }
    }
}
