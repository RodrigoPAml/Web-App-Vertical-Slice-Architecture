using MediatR;
using TasksManager.API.Services;
using TasksManager.Database.Enums;
using TasksManager.Shared.Common;
using TasksManager.Shared.Services.Logging.EntityLogs;

namespace TasksManager.API.Features.Boards.ReorderSteps
{
    public class ReorderStepsHandler(ReorderStepsRepository repository, UserContext userContext, BoardLogService boardLogService)
        : IRequestHandler<ReorderStepsCommand, Response<bool>>
    {
        public async Task<Response<bool>> Handle(ReorderStepsCommand request, CancellationToken ct)
        {
            if (!await userContext.IsValidUser() || await userContext.GetBoardAccessAsync(request.BoardId) != BoardAccessLevelEnum.Write)
                return Response<bool>.Error("Not allowed.", 403);

            var board = await repository.GetBoardAsync(request.BoardId, ct);
            if (board is null)
                return Response<bool>.Error("Board not found.", 404);

            var steps = await repository.GetStepsAsync(board.Id, ct);

            if (steps.Count != request.StepIds.Count || !steps.Select(s => s.Id).ToHashSet().SetEquals(request.StepIds))
                return Response<bool>.Error("The list must contain every step of the board.", 400);

            var oldNames = steps.Select(s => s.Name).ToList();
            var newNames = request.StepIds.Select(id => steps.First(s => s.Id == id).Name).ToList();

            if (oldNames.SequenceEqual(newNames))
                return true;

            await repository.ApplyOrderAsync(steps, request.StepIds, userContext.UserId.Value, ct);

            var snapshot = new BoardLogSnapshot(board.Name, board.Description);
            await boardLogService.LogUpdatedAsync(userContext.UserId, board.Id, snapshot, snapshot, oldNames, newNames, ct);

            return true;
        }
    }
}
