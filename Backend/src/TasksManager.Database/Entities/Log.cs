using System;
using System.Collections.Generic;

namespace TasksManager.Database.Entities;

public partial class Log
{
    public long Id { get; set; }

    public int Severity { get; set; }

    public int Type { get; set; }

    public int SubType { get; set; }

    public string Message { get; set; }

    public string IpAddress { get; set; }

    public Guid? ResponsibleId { get; set; }

    public Guid? AffectedUserId { get; set; }

    public long? AffectedBoardId { get; set; }

    public long? AffectedTaskId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User Responsible { get; set; }

    public virtual User AffectedUser { get; set; }

    public virtual Board AffectedBoard { get; set; }

    public virtual TaskItem AffectedTask { get; set; }

    public virtual ICollection<LogDetail> LogDetails { get; set; } = new List<LogDetail>();
}
