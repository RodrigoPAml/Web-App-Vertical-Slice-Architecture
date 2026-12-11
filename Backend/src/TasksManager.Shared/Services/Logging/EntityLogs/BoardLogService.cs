using TasksManager.Database.Enums;
using TasksManager.Shared.Services.Logging.Models;

namespace TasksManager.Shared.Services.Logging.EntityLogs
{
    public record BoardLogSnapshot(string Name, string Description);

    public class BoardLogService(FieldChangeLogService changeLogService, LogService logService)
    {
        public Task LogCreatedAsync(Guid? responsibleId, long boardId, BoardLogSnapshot snapshot, IEnumerable<string> stepNames, CancellationToken ct = default) =>
            changeLogService.LogCreateAsync(
                LogTypeEnum.Boards,
                LogSubTypeEnum.Created,
                "Board created",
                responsibleId,
                [
                    new LogFieldInput { Key = "name", FriendlyName = "Name", NewValue = snapshot.Name },
                    new LogFieldInput { Key = "description", FriendlyName = "Description", NewValue = snapshot.Description },
                    new LogFieldInput { Key = "steps", FriendlyName = "Steps", NewValue = string.Join(", ", stepNames) },
                ],
                new LogTarget(BoardId: boardId),
                ct: ct);

        public Task LogUpdatedAsync(
            Guid? responsibleId,
            long boardId,
            BoardLogSnapshot oldSnapshot,
            BoardLogSnapshot newSnapshot,
            IEnumerable<string> oldStepNames,
            IEnumerable<string> newStepNames,
            CancellationToken ct = default) =>
            changeLogService.LogUpdateAsync(
                LogTypeEnum.Boards,
                LogSubTypeEnum.Updated,
                "Board updated",
                responsibleId,
                [
                    new LogFieldInput { Key = "name", FriendlyName = "Name", OldValue = oldSnapshot.Name, NewValue = newSnapshot.Name },
                    new LogFieldInput { Key = "description", FriendlyName = "Description", OldValue = oldSnapshot.Description, NewValue = newSnapshot.Description },
                    new LogFieldInput { Key = "steps", FriendlyName = "Steps", OldValue = string.Join(", ", oldStepNames), NewValue = string.Join(", ", newStepNames) },
                ],
                new LogTarget(BoardId: boardId),
                ct: ct);

        public Task LogDeletedAsync(Guid? responsibleId, long boardId, string boardName, CancellationToken ct = default) =>
            logService.CreateAsync(new CreateLogModel
            {
                Severity = LogSeverityEnum.Warning,
                Type = LogTypeEnum.Boards,
                SubType = LogSubTypeEnum.Deleted,
                Message = $"Board \"{boardName}\" deleted",
                ResponsibleId = responsibleId,
                AffectedBoardId = boardId,
            }, ct);

        public Task LogUserAddedAsync(Guid? responsibleId, long boardId, Guid userId, string userEmail, BoardAccessLevelEnum accessLevel, CancellationToken ct = default) =>
            changeLogService.LogCreateAsync(
                LogTypeEnum.Boards,
                LogSubTypeEnum.UserAddedToBoard,
                $"User \"{userEmail}\" added to the board",
                responsibleId,
                [
                    new LogFieldInput { Key = "accessLevel", FriendlyName = "Access level", NewValue = accessLevel.ToString() },
                ],
                new LogTarget(UserId: userId, BoardId: boardId),
                ct: ct);

        public Task LogUserAccessChangedAsync(Guid? responsibleId, long boardId, Guid userId, string userEmail, BoardAccessLevelEnum oldAccessLevel, BoardAccessLevelEnum newAccessLevel, CancellationToken ct = default) =>
            changeLogService.LogUpdateAsync(
                LogTypeEnum.Boards,
                LogSubTypeEnum.Updated,
                $"Access of user \"{userEmail}\" to the board changed",
                responsibleId,
                [
                    new LogFieldInput { Key = "accessLevel", FriendlyName = "Access level", OldValue = oldAccessLevel.ToString(), NewValue = newAccessLevel.ToString() },
                ],
                new LogTarget(UserId: userId, BoardId: boardId),
                ct: ct);

        public Task LogUserRemovedAsync(Guid? responsibleId, long boardId, Guid userId, string userEmail, CancellationToken ct = default) =>
            logService.CreateAsync(new CreateLogModel
            {
                Severity = LogSeverityEnum.Warning,
                Type = LogTypeEnum.Boards,
                SubType = LogSubTypeEnum.UserRemovedFromBoard,
                Message = $"User \"{userEmail}\" removed from the board",
                ResponsibleId = responsibleId,
                AffectedUserId = userId,
                AffectedBoardId = boardId,
            }, ct);
    }
}
