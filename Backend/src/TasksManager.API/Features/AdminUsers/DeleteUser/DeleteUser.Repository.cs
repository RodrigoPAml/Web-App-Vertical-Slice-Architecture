using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;

namespace TasksManager.API.Features.AdminUsers.DeleteUser
{
    public class DeleteUserRepository(TasksManagerDbContext db)
    {
        // Tracked on purpose: the handler changes it and calls SaveAsync.
        public Task<User> GetUserAsync(Guid id, CancellationToken ct) =>
            db.Users.FirstOrDefaultAsync(u => u.Id == id && !u.Deleted, ct);

        public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
    }
}
