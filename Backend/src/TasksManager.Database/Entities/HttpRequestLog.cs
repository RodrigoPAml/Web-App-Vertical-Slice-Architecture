using System;
using System.Collections.Generic;

namespace TasksManager.Database.Entities;

public partial class HttpRequestLog
{
    public long Id { get; set; }

    public string Method { get; set; }

    public string Path { get; set; }

    public string QueryParams { get; set; }

    public string UserEmail { get; set; }

    public Guid? UserId { get; set; }

    public int StatusCode { get; set; }

    public int DurationMs { get; set; }

    public string Ip { get; set; }

    public string Origin { get; set; }

    public string Error { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User User { get; set; }
}
