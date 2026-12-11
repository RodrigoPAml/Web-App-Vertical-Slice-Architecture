using System;
using System.Collections.Generic;

namespace TasksManager.Database.Entities;

public partial class LogDetail
{
    public long Id { get; set; }

    public long LogId { get; set; }

    public string Details { get; set; }

    public string DetailsDataType { get; set; }

    public virtual Log Log { get; set; }
}
