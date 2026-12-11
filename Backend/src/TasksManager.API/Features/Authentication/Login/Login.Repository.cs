using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;

namespace TasksManager.API.Features.Authentication.Login
{
    public class LoginRepository(TasksManagerDbContext db)
    {
        public Task<User> GetByEmailAsync(string email, CancellationToken ct)
        {
            return db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email && !u.Deleted, ct);
        }
    }
}
