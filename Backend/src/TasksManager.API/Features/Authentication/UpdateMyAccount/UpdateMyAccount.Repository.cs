using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;

namespace TasksManager.API.Features.Authentication.UpdateMyAccount
{
    public class UpdateMyAccountRepository(TasksManagerDbContext db)
    {
        // Tracked on purpose: the handler changes it and calls SaveAsync.
        public Task<User> GetUserAsync(Guid userId, CancellationToken ct) =>
            db.Users.FirstOrDefaultAsync(u => u.Id == userId && !u.Deleted && u.Active, ct);

        public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
    }
}
