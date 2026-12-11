using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;

namespace TasksManager.API.Features.Authentication.Me
{
    public class MeRepository(TasksManagerDbContext db)
    {
        public Task<User> GetUserAsync(Guid userId, CancellationToken ct) =>
            db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId && !u.Deleted && u.Active, ct);
    }
}
