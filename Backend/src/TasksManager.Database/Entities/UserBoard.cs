using System;
using System.Collections.Generic;

namespace TasksManager.Database.Entities;

public partial class UserBoard
{
    public Guid UserId { get; set; }

    public long BoardId { get; set; }

    public int AccessLevel { get; set; }

    public DateTime CreatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime UpdatedAt { get; set; }

    public Guid? UpdatedBy { get; set; }

    public virtual User User { get; set; }

    public virtual Board Board { get; set; }

    public virtual User CreatedByNavigation { get; set; }

    public virtual User UpdatedByNavigation { get; set; }
}
