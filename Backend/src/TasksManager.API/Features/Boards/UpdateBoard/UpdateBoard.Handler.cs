using MediatR;
using TasksManager.API.Services;
using TasksManager.Database.Enums;
using TasksManager.Shared.Common;
using TasksManager.Shared.Services.Logging.EntityLogs;

namespace TasksManager.API.Features.Boards.UpdateBoard
{
    public class UpdateBoardHandler(UpdateBoardRepository repository, UserContext userContext, BoardLogService boardLogService)
        : IRequestHandler<UpdateBoardCommand, Response<bool>>
    {
        public async Task<Response<bool>> Handle(UpdateBoardCommand request, CancellationToken ct)
        {
            if (!await userContext.IsValidUser() || await userContext.GetBoardAccessAsync(request.BoardId) != BoardAccessLevelEnum.Write)
                return Response<bool>.Error("Not allowed.", 403);

            var board = await repository.GetBoardAsync(request.BoardId, ct);
            if (board is null)
                return Response<bool>.Error("Board not found.", 404);

            var oldSnapshot = new BoardLogSnapshot(board.Name, board.Description);

            board.Name = request.Name.Trim();
            board.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
            board.UpdatedAt = DateTime.UtcNow;
            board.UpdatedBy = userContext.UserId;
            await repository.SaveAsync(ct);

            var stepNames = await repository.GetStepNamesAsync(board.Id, ct);
            await boardLogService.LogUpdatedAsync(
                userContext.UserId, board.Id, oldSnapshot, new BoardLogSnapshot(board.Name, board.Description), stepNames, stepNames, ct);

            return true;
        }
    }
}
