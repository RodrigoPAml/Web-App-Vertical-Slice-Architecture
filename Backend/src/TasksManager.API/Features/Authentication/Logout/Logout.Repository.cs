using Microsoft.EntityFrameworkCore;
using TasksManager.Database.Context;
using TasksManager.Database.Entities;

namespace TasksManager.API.Features.Authentication.Logout
{
    public class LogoutRepository(TasksManagerDbContext db)
    {
        public async Task RevokeAsync(string jti, Guid? userId, DateTime expiresAt, CancellationToken ct)
        {
            if (!await db.RevokedTokens.AnyAsync(t => t.Jti == jti, ct))
            {
                db.RevokedTokens.Add(new RevokedToken
                {
                    Jti = jti,
                    UserId = userId,
                    ExpiresAt = expiresAt,
                    RevokedAt = DateTime.UtcNow,
                });
                await db.SaveChangesAsync(ct);
            }

            // Expired tokens are rejected anyway, so their rows are no longer needed.
            await db.RevokedTokens.Where(t => t.ExpiresAt < DateTime.UtcNow).ExecuteDeleteAsync(ct);
        }
    }
}
