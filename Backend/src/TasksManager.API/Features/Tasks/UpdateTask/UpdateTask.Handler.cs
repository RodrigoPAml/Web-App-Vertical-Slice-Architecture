using MediatR;
using TasksManager.API.Services;
using TasksManager.Database.Enums;
using TasksManager.Shared.Common;
using TasksManager.Shared.Services.Logging.EntityLogs;

namespace TasksManager.API.Features.Tasks.UpdateTask
{
    public class UpdateTaskHandler(UpdateTaskRepository repository, UserContext userContext, TaskLogService taskLogService)
        : IRequestHandler<UpdateTaskCommand, Response<bool>>
    {
        public async Task<Response<bool>> Handle(UpdateTaskCommand request, CancellationToken ct)
        {
            if (!await userContext.IsValidUser() || await userContext.GetBoardAccessAsync(request.BoardId) != BoardAccessLevelEnum.Write)
                return Response<bool>.Error("Not allowed.", 403);

            var task = await repository.GetTaskAsync(request.BoardId, request.TaskId, ct);
            if (task is null)
                return Response<bool>.Error("Task not found.", 404);

            // A user who already is the assignee stays valid even if they lost access since.
            var assignee = request.AssigneeId.HasValue && request.AssigneeId != task.AssigneeId
                ? await repository.GetAssignableUserAsync(request.BoardId, request.AssigneeId.Value, await userContext.IsAdmin(), ct)
                : null;
            if (request.AssigneeId.HasValue && request.AssigneeId != task.AssigneeId && assignee is null)
                return Response<bool>.Error("The assignee must be an active user with access to the board.", 400);

            var oldSnapshot = new TaskLogSnapshot(task.Title, task.Description, task.Assignee?.Name, task.DueDate?.ToString("yyyy-MM-dd"));

            task.Title = request.Title.Trim();
            task.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
            task.AssigneeId = request.AssigneeId;
            task.DueDate = request.DueDate;
            task.UpdatedAt = DateTime.UtcNow;
            task.UpdatedBy = userContext.UserId;
            await repository.SaveAsync(ct);

            var assigneeName = request.AssigneeId is null ? null : assignee?.Name ?? oldSnapshot.Assignee;
            var newSnapshot = new TaskLogSnapshot(task.Title, task.Description, assigneeName, task.DueDate?.ToString("yyyy-MM-dd"));
            await taskLogService.LogUpdatedAsync(userContext.UserId, task.BoardId, task.Id, oldSnapshot, newSnapshot, ct);

            return true;
        }
    }
}
