using MediatR;
using TasksManager.API.Services;
using TasksManager.Database.Enums;
using TasksManager.Shared.Common;
using TasksManager.Shared.Services.Logging.EntityLogs;

namespace TasksManager.API.Features.Tasks.CreateTask
{
    public class CreateTaskHandler(CreateTaskRepository repository, UserContext userContext, TaskLogService taskLogService)
        : IRequestHandler<CreateTaskCommand, Response<CreateTaskResponse>>
    {
        public async Task<Response<CreateTaskResponse>> Handle(CreateTaskCommand request, CancellationToken ct)
        {
            if (!await userContext.IsValidUser() || await userContext.GetBoardAccessAsync(request.BoardId) != BoardAccessLevelEnum.Write)
                return Response<CreateTaskResponse>.Error("Not allowed.", 403);

            var step = await repository.GetStepAsync(request.BoardId, request.StepId, ct);
            if (step is null)
                return Response<CreateTaskResponse>.Error("Step not found.", 404);

            var assignee = request.AssigneeId.HasValue
                ? await repository.GetAssignableUserAsync(request.BoardId, request.AssigneeId.Value, await userContext.IsAdmin(), ct)
                : null;
            if (request.AssigneeId.HasValue && assignee is null)
                return Response<CreateTaskResponse>.Error("The assignee must be an active user with access to the board.", 400);

            var title = request.Title.Trim();
            var description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();

            var task = await repository.AddAsync(request.BoardId, step.Id, title, description, assignee?.Id, request.DueDate, userContext.UserId.Value, ct);

            await taskLogService.LogCreatedAsync(
                userContext.UserId, request.BoardId, task.Id,
                new TaskLogSnapshot(task.Title, task.Description, assignee?.Name, task.DueDate?.ToString("yyyy-MM-dd")),
                step.Name, ct);

            return Response<CreateTaskResponse>.Ok(new CreateTaskResponse
            {
                Id = task.Id,
                StepId = task.StepId,
                Title = task.Title,
                Description = task.Description,
                AssigneeId = assignee?.Id,
                AssigneeName = assignee?.Name,
                DueDate = task.DueDate,
                CreatedAt = task.CreatedAt,
                UpdatedAt = task.UpdatedAt,
            }, 201);
        }
    }
}
