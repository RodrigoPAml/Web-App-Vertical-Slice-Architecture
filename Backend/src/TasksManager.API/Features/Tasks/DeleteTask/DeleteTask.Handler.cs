using MediatR;
using TasksManager.API.Services;
using TasksManager.Database.Enums;
using TasksManager.Shared.Common;
using TasksManager.Shared.Services.Logging.EntityLogs;

namespace TasksManager.API.Features.Tasks.DeleteTask
{
    public class DeleteTaskHandler(DeleteTaskRepository repository, UserContext userContext, TaskLogService taskLogService)
        : IRequestHandler<DeleteTaskCommand, Response<bool>>
    {
        public async Task<Response<bool>> Handle(DeleteTaskCommand request, CancellationToken ct)
        {
            if (!await userContext.IsValidUser() || await userContext.GetBoardAccessAsync(request.BoardId) != BoardAccessLevelEnum.Write)
                return Response<bool>.Error("Not allowed.", 403);

            var task = await repository.GetTaskAsync(request.BoardId, request.TaskId, ct);
            if (task is null)
                return Response<bool>.Error("Task not found.", 404);

            task.Deleted = true;
            task.UpdatedAt = DateTime.UtcNow;
            task.UpdatedBy = userContext.UserId;
            await repository.SaveAsync(ct);

            await taskLogService.LogDeletedAsync(userContext.UserId, task.BoardId, task.Id, task.Title, ct);

            return true;
        }
    }
}
