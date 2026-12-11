using MediatR;
using TasksManager.API.Services;
using TasksManager.Database.Enums;
using TasksManager.Shared.Common;
using TasksManager.Shared.Services.Logging.EntityLogs;

namespace TasksManager.API.Features.Tasks.MoveTask
{
    public class MoveTaskHandler(MoveTaskRepository repository, UserContext userContext, TaskLogService taskLogService)
        : IRequestHandler<MoveTaskCommand, Response<bool>>
    {
        public async Task<Response<bool>> Handle(MoveTaskCommand request, CancellationToken ct)
        {
            if (!await userContext.IsValidUser() || await userContext.GetBoardAccessAsync(request.BoardId) != BoardAccessLevelEnum.Write)
                return Response<bool>.Error("Not allowed.", 403);

            var task = await repository.GetTaskAsync(request.BoardId, request.TaskId, ct);
            if (task is null)
                return Response<bool>.Error("Task not found.", 404);

            var target = await repository.GetStepAsync(request.BoardId, request.StepId, ct);
            if (target is null)
                return Response<bool>.Error("Step not found.", 404);

            var changedStep = task.StepId != target.Id;
            var oldStepName = task.Step.Name;

            // The target step's tasks without this one, with this one inserted where it was dropped.
            var siblings = await repository.GetStepTasksAsync(target.Id, task.Id, ct);
            var index = Math.Clamp(request.Index ?? siblings.Count, 0, siblings.Count);
            siblings.Insert(index, task);

            var now = DateTime.UtcNow;
            var changed = changedStep;

            for (var i = 0; i < siblings.Count; i++)
            {
                if (siblings[i].Position == i + 1)
                    continue;

                siblings[i].Position = i + 1;
                changed = true;
            }

            if (!changed)
                return true;

            task.StepId = target.Id;
            task.UpdatedAt = now;
            task.UpdatedBy = userContext.UserId;
            await repository.SaveAsync(ct);

            if (changedStep)
                await taskLogService.LogMovedAsync(userContext.UserId, task.BoardId, task.Id, task.Title, oldStepName, target.Name, ct);

            return true;
        }
    }
}
