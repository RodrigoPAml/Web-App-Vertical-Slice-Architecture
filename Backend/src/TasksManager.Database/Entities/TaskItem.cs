using System;
using System.Collections.Generic;

namespace TasksManager.Database.Entities;

public partial class TaskItem
{
    public long Id { get; set; }

    public long BoardId { get; set; }

    public long StepId { get; set; }

    public string Title { get; set; }

    public string Description { get; set; }

    public int Position { get; set; }

    public Guid? AssigneeId { get; set; }

    public DateOnly? DueDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime UpdatedAt { get; set; }

    public Guid? UpdatedBy { get; set; }

    public bool Deleted { get; set; }

    public virtual Board Board { get; set; }

    public virtual BoardStep Step { get; set; }

    public virtual User Assignee { get; set; }

    public virtual User CreatedByNavigation { get; set; }

    public virtual User UpdatedByNavigation { get; set; }

    public virtual ICollection<Log> Logs { get; set; } = new List<Log>();
}
