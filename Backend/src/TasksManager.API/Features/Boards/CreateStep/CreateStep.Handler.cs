using MediatR;
using TasksManager.API.Services;
using TasksManager.Database.Enums;
using TasksManager.Shared.Common;
using TasksManager.Shared.Services.Logging.EntityLogs;

namespace TasksManager.API.Features.Boards.CreateStep
{
    public class CreateStepHandler(CreateStepRepository repository, UserContext userContext, BoardLogService boardLogService)
        : IRequestHandler<CreateStepCommand, Response<StepResponse>>
    {
        public async Task<Response<StepResponse>> Handle(CreateStepCommand request, CancellationToken ct)
        {
            if (!await userContext.IsValidUser() || await userContext.GetBoardAccessAsync(request.BoardId) != BoardAccessLevelEnum.Write)
                return Response<StepResponse>.Error("Not allowed.", 403);

            var board = await repository.GetBoardAsync(request.BoardId, ct);
            if (board is null)
                return Response<StepResponse>.Error("Board not found.", 404);

            var oldNames = await repository.GetStepNamesAsync(board.Id, ct);
            var step = await repository.AddAsync(board.Id, request.Name.Trim(), userContext.UserId.Value, ct);

            var snapshot = new BoardLogSnapshot(board.Name, board.Description);
            await boardLogService.LogUpdatedAsync(userContext.UserId, board.Id, snapshot, snapshot, oldNames, [.. oldNames, step.Name], ct);

            return Response<StepResponse>.Ok(new StepResponse { Id = step.Id, Name = step.Name, Order = step.Order }, 201);
        }
    }
}
