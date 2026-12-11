using System.ComponentModel;

namespace TasksManager.Database.Enums
{
    public enum LogSubTypeEnum
    {
        [Description("none")]
        None = 0,
        [Description("created")]
        Created = 1,
        [Description("updated")]
        Updated = 2,
        [Description("deleted")]
        Deleted = 3,
        [Description("login")]
        Login = 4,
        [Description("update_my_account")]
        UpdateMyAccount = 5,
        [Description("forgot_password_requested")]
        ForgotPasswordRequested = 6,
        [Description("password_reset")]
        PasswordReset = 7,
        [Description("user_added_to_board")]
        UserAddedToBoard = 8,
        [Description("user_removed_from_board")]
        UserRemovedFromBoard = 9,
        [Description("task_moved")]
        TaskMoved = 10,
    }
}
