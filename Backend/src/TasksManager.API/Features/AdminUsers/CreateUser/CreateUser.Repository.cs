using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;

namespace TasksManager.API.Features.AdminUsers.CreateUser
{
    public class CreateUserRepository(TasksManagerDbContext db)
    {
        // Includes soft-deleted users: the unique index on Email still applies to them.
        public Task<bool> EmailExistsAsync(string email, CancellationToken ct)
        {
            var e = email.ToLower();
            return db.Users.AsNoTracking().AnyAsync(u => u.Email.ToLower() == e, ct);
        }

        public async Task AddAsync(User user, CancellationToken ct)
        {
            db.Users.Add(user);
            await db.SaveChangesAsync(ct);
        }
    }
}
