using System;

namespace TasksManager.Database.Entities;

public partial class RevokedToken
{
    public string Jti { get; set; }

    public Guid? UserId { get; set; }

    public DateTime ExpiresAt { get; set; }

    public DateTime RevokedAt { get; set; }

    public virtual User User { get; set; }
}
