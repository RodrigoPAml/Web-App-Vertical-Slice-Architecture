using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;

namespace TasksManager.API.Features.AdminUsers.UpdateUser
{
    public class UpdateUserRepository(TasksManagerDbContext db)
    {
        // Tracked on purpose: the handler changes it and calls SaveAsync.
        public Task<User> GetUserAsync(Guid id, CancellationToken ct) =>
            db.Users.FirstOrDefaultAsync(u => u.Id == id && !u.Deleted, ct);

        // Includes soft-deleted users: the unique index on Email still applies to them.
        public Task<bool> EmailTakenAsync(string email, Guid exceptUserId, CancellationToken ct)
        {
            var e = email.ToLower();
            return db.Users.AsNoTracking().AnyAsync(u => u.Id != exceptUserId && u.Email.ToLower() == e, ct);
        }

        public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
    }
}
