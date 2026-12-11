using TasksManager.Database.Enums;
using TasksManager.Shared.Services.Logging.Models;

namespace TasksManager.Shared.Services.Logging.EntityLogs
{
    public class UserLogService(FieldChangeLogService changeLogService, LogService logService)
    {
        /// <summary>User created by an admin.</summary>
        public Task LogCreatedAsync(Guid? responsibleId, Guid userId, string name, string email, UserProfileEnum profile, CancellationToken ct = default) =>
            changeLogService.LogCreateAsync(
                LogTypeEnum.Users,
                LogSubTypeEnum.Created,
                "User created",
                responsibleId,
                [
                    new LogFieldInput { Key = "name", FriendlyName = "Name", NewValue = name },
                    new LogFieldInput { Key = "email", FriendlyName = "Email", NewValue = email },
                    new LogFieldInput { Key = "password", FriendlyName = "Password", Sensitive = true },
                    new LogFieldInput { Key = "profile", FriendlyName = "Profile", NewValue = profile.ToString() },
                ],
                new LogTarget(UserId: userId),
                ct: ct);

        /// <summary>User updated by an admin.</summary>
        public Task LogUpdatedAsync(
            Guid? responsibleId,
            Guid userId,
            string oldName, string newName,
            string oldEmail, string newEmail,
            UserProfileEnum oldProfile, UserProfileEnum newProfile,
            bool oldActive, bool newActive,
            bool isChangingPassword,
            CancellationToken ct = default) =>
            changeLogService.LogUpdateAsync(
                LogTypeEnum.Users,
                LogSubTypeEnum.Updated,
                "User updated",
                responsibleId,
                [
                    new LogFieldInput { Key = "name", FriendlyName = "Name", OldValue = oldName, NewValue = newName },
                    new LogFieldInput { Key = "email", FriendlyName = "Email", OldValue = oldEmail, NewValue = newEmail },
                    new LogFieldInput { Key = "profile", FriendlyName = "Profile", OldValue = oldProfile.ToString(), NewValue = newProfile.ToString() },
                    new LogFieldInput { Key = "active", FriendlyName = "Active", OldValue = oldActive, NewValue = newActive },
                    new LogFieldInput { Key = "password", FriendlyName = "Password", Sensitive = true, Changed = isChangingPassword },
                ],
                new LogTarget(UserId: userId),
                ct: ct);

        /// <summary>User updating their own account.</summary>
        public Task LogSelfUpdatedAsync(Guid userId, string oldName, string newName, bool isChangingPassword, CancellationToken ct = default) =>
            changeLogService.LogUpdateAsync(
                LogTypeEnum.Users,
                LogSubTypeEnum.UpdateMyAccount,
                "User updated their own account",
                userId,
                [
                    new LogFieldInput { Key = "name", FriendlyName = "Name", OldValue = oldName, NewValue = newName },
                    new LogFieldInput { Key = "password", FriendlyName = "Password", Sensitive = true, Changed = isChangingPassword },
                ],
                new LogTarget(UserId: userId),
                ct: ct);

        public Task LogDeletedAsync(Guid? responsibleId, Guid userId, string userName, CancellationToken ct = default) =>
            logService.CreateAsync(new CreateLogModel
            {
                Severity = LogSeverityEnum.Warning,
                Type = LogTypeEnum.Users,
                SubType = LogSubTypeEnum.Deleted,
                Message = $"User \"{userName}\" deleted",
                ResponsibleId = responsibleId,
                AffectedUserId = userId,
            }, ct);
    }
}
