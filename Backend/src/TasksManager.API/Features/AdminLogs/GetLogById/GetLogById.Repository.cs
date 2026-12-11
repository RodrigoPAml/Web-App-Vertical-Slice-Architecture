using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;

namespace TasksManager.API.Features.AdminLogs.GetLogById
{
    public class GetLogByIdRepository(TasksManagerDbContext db)
    {
        public Task<Log> GetByIdAsync(long id, CancellationToken ct) =>
            db.Logs
                .AsNoTracking()
                .Include(l => l.Responsible)
                .Include(l => l.AffectedUser)
                .Include(l => l.AffectedBoard)
                .Include(l => l.AffectedTask)
                .Include(l => l.LogDetails)
                .FirstOrDefaultAsync(l => l.Id == id, ct);
    }
}
