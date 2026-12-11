using MediatR;
using TasksManager.API.Services;
using TasksManager.Database.Enums;
using TasksManager.Shared.Common;
using TasksManager.Shared.Services.Logging.EntityLogs;

namespace TasksManager.API.Features.Boards.DeleteBoard
{
    public class DeleteBoardHandler(DeleteBoardRepository repository, UserContext userContext, BoardLogService boardLogService)
        : IRequestHandler<DeleteBoardCommand, Response<bool>>
    {
        public async Task<Response<bool>> Handle(DeleteBoardCommand request, CancellationToken ct)
        {
            if (!await userContext.IsValidUser() || await userContext.GetBoardAccessAsync(request.BoardId) != BoardAccessLevelEnum.Write)
                return Response<bool>.Error("Not allowed.", 403);

            var board = await repository.GetBoardAsync(request.BoardId, ct);
            if (board is null)
                return Response<bool>.Error("Board not found.", 404);

            // Soft delete: steps, tasks and access rows stay, the board just stops being listed.
            board.Deleted = true;
            board.UpdatedAt = DateTime.UtcNow;
            board.UpdatedBy = userContext.UserId;
            await repository.SaveAsync(ct);

            await boardLogService.LogDeletedAsync(userContext.UserId, board.Id, board.Name, ct);

            return true;
        }
    }
}
