using TasksManager.Database.Enums;
using TasksManager.Shared.Services.Logging.Models;

namespace TasksManager.Shared.Services.Logging.EntityLogs
{
    public record TaskLogSnapshot(string Title, string Description, string Assignee = null, string DueDate = null);

    public class TaskLogService(FieldChangeLogService changeLogService, LogService logService)
    {
        public Task LogCreatedAsync(Guid? responsibleId, long boardId, long taskId, TaskLogSnapshot snapshot, string stepName, CancellationToken ct = default) =>
            changeLogService.LogCreateAsync(
                LogTypeEnum.Tasks,
                LogSubTypeEnum.Created,
                "Task created",
                responsibleId,
                [
                    new LogFieldInput { Key = "title", FriendlyName = "Title", NewValue = snapshot.Title },
                    new LogFieldInput { Key = "description", FriendlyName = "Description", NewValue = snapshot.Description },
                    new LogFieldInput { Key = "assignee", FriendlyName = "Assignee", NewValue = snapshot.Assignee },
                    new LogFieldInput { Key = "dueDate", FriendlyName = "Due date", NewValue = snapshot.DueDate },
                    new LogFieldInput { Key = "step", FriendlyName = "Step", NewValue = stepName },
                ],
                new LogTarget(BoardId: boardId, TaskId: taskId),
                ct: ct);

        public Task LogUpdatedAsync(Guid? responsibleId, long boardId, long taskId, TaskLogSnapshot oldSnapshot, TaskLogSnapshot newSnapshot, CancellationToken ct = default) =>
            changeLogService.LogUpdateAsync(
                LogTypeEnum.Tasks,
                LogSubTypeEnum.Updated,
                "Task updated",
                responsibleId,
                [
                    new LogFieldInput { Key = "title", FriendlyName = "Title", OldValue = oldSnapshot.Title, NewValue = newSnapshot.Title },
                    new LogFieldInput { Key = "description", FriendlyName = "Description", OldValue = oldSnapshot.Description, NewValue = newSnapshot.Description },
                    new LogFieldInput { Key = "assignee", FriendlyName = "Assignee", OldValue = oldSnapshot.Assignee, NewValue = newSnapshot.Assignee },
                    new LogFieldInput { Key = "dueDate", FriendlyName = "Due date", OldValue = oldSnapshot.DueDate, NewValue = newSnapshot.DueDate },
                ],
                new LogTarget(BoardId: boardId, TaskId: taskId),
                ct: ct);

        public Task LogMovedAsync(Guid? responsibleId, long boardId, long taskId, string taskTitle, string oldStepName, string newStepName, CancellationToken ct = default) =>
            changeLogService.LogUpdateAsync(
                LogTypeEnum.Tasks,
                LogSubTypeEnum.TaskMoved,
                $"Task \"{taskTitle}\" moved from \"{oldStepName}\" to \"{newStepName}\"",
                responsibleId,
                [
                    new LogFieldInput { Key = "step", FriendlyName = "Step", OldValue = oldStepName, NewValue = newStepName },
                ],
                new LogTarget(BoardId: boardId, TaskId: taskId),
                ct: ct);

        public Task LogDeletedAsync(Guid? responsibleId, long boardId, long taskId, string taskTitle, CancellationToken ct = default) =>
            logService.CreateAsync(new CreateLogModel
            {
                Severity = LogSeverityEnum.Warning,
                Type = LogTypeEnum.Tasks,
                SubType = LogSubTypeEnum.Deleted,
                Message = $"Task \"{taskTitle}\" deleted",
                ResponsibleId = responsibleId,
                AffectedBoardId = boardId,
                AffectedTaskId = taskId,
            }, ct);
    }
}
