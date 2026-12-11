using System;
using System.Collections.Generic;

namespace TasksManager.Database.Entities;

public partial class BoardStep
{
    public long Id { get; set; }

    public long BoardId { get; set; }

    public string Name { get; set; }

    public int Order { get; set; }

    public DateTime CreatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime UpdatedAt { get; set; }

    public Guid? UpdatedBy { get; set; }

    public bool Deleted { get; set; }

    public virtual Board Board { get; set; }

    public virtual User CreatedByNavigation { get; set; }

    public virtual User UpdatedByNavigation { get; set; }

    public virtual ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
