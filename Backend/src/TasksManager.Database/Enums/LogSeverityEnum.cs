using System.ComponentModel;

namespace TasksManager.Database.Enums
{
    public enum LogSeverityEnum
    {
        [Description("info")]
        Info = 0,
        [Description("warning")]
        Warning = 1,
        [Description("error")]
        Error = 2,
        [Description("critical")]
        Critical = 3
    }
}
