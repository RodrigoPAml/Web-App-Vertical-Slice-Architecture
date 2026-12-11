using System.ComponentModel;

namespace TasksManager.Database.Enums
{
    public enum LogTypeEnum
    {
        [Description("general")]
        General = 1,
        [Description("authentication")]
        Authentication = 2,
        [Description("users")]
        Users = 3,
        [Description("boards")]
        Boards = 4,
        [Description("tasks")]
        Tasks = 5,
    }
}
