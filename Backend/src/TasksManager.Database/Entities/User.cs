using System;
using System.Collections.Generic;

namespace TasksManager.Database.Entities;

public partial class User
{
    public Guid Id { get; set; }

    public string Name { get; set; }

    public string Email { get; set; }

    public string Password { get; set; }

    public int Profile { get; set; }

    public bool Active { get; set; }

    public DateTime CreatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime UpdatedAt { get; set; }

    public Guid? UpdatedBy { get; set; }

    public bool Deleted { get; set; }

    public virtual User CreatedByNavigation { get; set; }

    public virtual User UpdatedByNavigation { get; set; }

    public virtual ICollection<User> InverseCreatedByNavigation { get; set; } = new List<User>();

    public virtual ICollection<User> InverseUpdatedByNavigation { get; set; } = new List<User>();

    public virtual ICollection<UserBoard> UserBoards { get; set; } = new List<UserBoard>();

    public virtual ICollection<UserBoard> UserBoardCreatedByNavigations { get; set; } = new List<UserBoard>();

    public virtual ICollection<UserBoard> UserBoardUpdatedByNavigations { get; set; } = new List<UserBoard>();

    public virtual ICollection<Board> BoardCreatedByNavigations { get; set; } = new List<Board>();

    public virtual ICollection<Board> BoardUpdatedByNavigations { get; set; } = new List<Board>();

    public virtual ICollection<BoardStep> BoardStepCreatedByNavigations { get; set; } = new List<BoardStep>();

    public virtual ICollection<BoardStep> BoardStepUpdatedByNavigations { get; set; } = new List<BoardStep>();

    public virtual ICollection<TaskItem> TaskCreatedByNavigations { get; set; } = new List<TaskItem>();

    public virtual ICollection<TaskItem> TaskUpdatedByNavigations { get; set; } = new List<TaskItem>();

    public virtual ICollection<HttpRequestLog> HttpRequestLogs { get; set; } = new List<HttpRequestLog>();

    public virtual ICollection<Log> LogAffectedUsers { get; set; } = new List<Log>();

    public virtual ICollection<Log> LogResponsibles { get; set; } = new List<Log>();
}
