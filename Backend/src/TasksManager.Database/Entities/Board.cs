using System;
using System.Collections.Generic;

namespace TasksManager.Database.Entities;

public partial class Board
{
    public long Id { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public DateTime CreatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime UpdatedAt { get; set; }

    public Guid? UpdatedBy { get; set; }

    public bool Deleted { get; set; }

    public virtual User CreatedByNavigation { get; set; }

    public virtual User UpdatedByNavigation { get; set; }

    public virtual ICollection<UserBoard> UserBoards { get; set; } = new List<UserBoard>();

    public virtual ICollection<BoardStep> BoardSteps { get; set; } = new List<BoardStep>();

    public virtual ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();

    public virtual ICollection<Log> Logs { get; set; } = new List<Log>();
}
