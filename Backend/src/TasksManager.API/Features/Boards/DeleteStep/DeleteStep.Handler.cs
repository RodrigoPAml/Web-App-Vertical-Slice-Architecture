using MediatR;
using TasksManager.API.Services;
using TasksManager.Database.Enums;
using TasksManager.Shared.Common;
using TasksManager.Shared.Services.Logging.EntityLogs;

namespace TasksManager.API.Features.Boards.DeleteStep
{
    public class DeleteStepHandler(DeleteStepRepository repository, UserContext userContext, BoardLogService boardLogService)
        : IRequestHandler<DeleteStepCommand, Response<bool>>
    {
        public async Task<Response<bool>> Handle(DeleteStepCommand request, CancellationToken ct)
        {
            if (!await userContext.IsValidUser() || await userContext.GetBoardAccessAsync(request.BoardId) != BoardAccessLevelEnum.Write)
                return Response<bool>.Error("Not allowed.", 403);

            var board = await repository.GetBoardAsync(request.BoardId, ct);
            if (board is null)
                return Response<bool>.Error("Board not found.", 404);

            var step = await repository.GetStepAsync(board.Id, request.StepId, ct);
            if (step is null)
                return Response<bool>.Error("Step not found.", 404);

            if (await repository.HasTasksAsync(step.Id, ct))
                return Response<bool>.Error("This step still has tasks. Move or delete them first.", 400);

            var oldNames = await repository.GetStepNamesAsync(board.Id, ct);

            step.Deleted = true;
            step.UpdatedAt = DateTime.UtcNow;
            step.UpdatedBy = userContext.UserId;
            await repository.SaveAsync(ct);

            var newNames = await repository.GetStepNamesAsync(board.Id, ct);
            var snapshot = new BoardLogSnapshot(board.Name, board.Description);
            await boardLogService.LogUpdatedAsync(userContext.UserId, board.Id, snapshot, snapshot, oldNames, newNames, ct);

            return true;
        }
    }
}
