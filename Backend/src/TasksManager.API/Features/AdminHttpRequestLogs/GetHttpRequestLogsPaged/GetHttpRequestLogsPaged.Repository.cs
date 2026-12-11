using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;

namespace TasksManager.API.Features.AdminHttpRequestLogs.GetHttpRequestLogsPaged
{
    public class GetHttpRequestLogsPagedRepository(TasksManagerDbContext db)
    {
        public async Task<(List<HttpRequestLog> Items, int Total)> GetPagedAsync(GetHttpRequestLogsPagedQuery q, CancellationToken ct)
        {
            var query = db.HttpRequestLogs
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q.Search))
            {
                var s = q.Search.Trim().ToLower();
                query = query.Where(l => l.Path.ToLower().Contains(s));
            }

            if (!string.IsNullOrWhiteSpace(q.Method))
                query = query.Where(l => l.Method == q.Method);

            if (q.StatusCode.HasValue)
                query = query.Where(l => l.StatusCode == q.StatusCode.Value);

            if (q.UserId.HasValue)
                query = query.Where(l => l.UserId == q.UserId.Value);

            if (q.CreatedFrom.HasValue)
                query = query.Where(l => l.CreatedAt >= q.CreatedFrom.Value);

            if (q.CreatedTo.HasValue)
                query = query.Where(l => l.CreatedAt <= q.CreatedTo.Value);

            query = q.Sort switch
            {
                HttpRequestLogSortEnum.CreatedAtAsc => query.OrderBy(l => l.CreatedAt),
                HttpRequestLogSortEnum.DurationMsDesc => query.OrderByDescending(l => l.DurationMs),
                HttpRequestLogSortEnum.DurationMsAsc => query.OrderBy(l => l.DurationMs),
                _ => query.OrderByDescending(l => l.CreatedAt),
            };

            var total = await query.CountAsync(ct);
            var items = await query
                .Skip((q.Page - 1) * q.PageSize)
                .Take(q.PageSize)
                .ToListAsync(ct);

            return (items, total);
        }
    }
}
