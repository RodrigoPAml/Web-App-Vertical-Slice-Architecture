using MediatR;
using TasksManager.API.Services;
using TasksManager.Database.Entities;
using TasksManager.Database.Enums;
using TasksManager.Shared.Common;
using TasksManager.Shared.Services.Logging.EntityLogs;

namespace TasksManager.API.Features.Boards.SetBoardAccess
{
    public class SetBoardAccessHandler(SetBoardAccessRepository repository, UserContext userContext, BoardLogService boardLogService)
        : IRequestHandler<SetBoardAccessCommand, Response<bool>>
    {
        public async Task<Response<bool>> Handle(SetBoardAccessCommand request, CancellationToken ct)
        {
            if (!await userContext.IsValidUser() || await userContext.GetBoardAccessAsync(request.BoardId) != BoardAccessLevelEnum.Write)
                return Response<bool>.Error("Not allowed.", 403);

            if (!await repository.BoardExistsAsync(request.BoardId, ct))
                return Response<bool>.Error("Board not found.", 404);

            // A regular user cannot take away or downgrade their own access (they would lock themselves out).
            // An admin can: they keep editing every board anyway.
            if (request.UserId == userContext.UserId
                && request.AccessLevel != BoardAccessLevelEnum.Write
                && !await userContext.IsAdmin())
                return Response<bool>.Error("You cannot reduce your own access to this board.", 400);

            var target = await repository.GetActiveUserAsync(request.UserId, ct);
            if (target is null)
                return Response<bool>.Error("User not found.", 404);

            var existing = await repository.GetAccessAsync(request.BoardId, request.UserId, ct);
            var now = DateTime.UtcNow;

            if (request.AccessLevel is null)
            {
                if (existing is null)
                    return true;

                repository.Remove(existing);
                await repository.SaveAsync(ct);
                await boardLogService.LogUserRemovedAsync(userContext.UserId, request.BoardId, target.Id, target.Email, ct);
                return true;
            }

            var level = request.AccessLevel.Value;

            if (existing is null)
            {
                repository.Add(new UserBoard
                {
                    UserId = target.Id,
                    BoardId = request.BoardId,
                    AccessLevel = (int)level,
                    CreatedAt = now,
                    CreatedBy = userContext.UserId,
                    UpdatedAt = now,
                    UpdatedBy = userContext.UserId,
                });
                await repository.SaveAsync(ct);
                await boardLogService.LogUserAddedAsync(userContext.UserId, request.BoardId, target.Id, target.Email, level, ct);
                return true;
            }

            var oldLevel = (BoardAccessLevelEnum)existing.AccessLevel;
            if (oldLevel == level)
                return true;

            existing.AccessLevel = (int)level;
            existing.UpdatedAt = now;
            existing.UpdatedBy = userContext.UserId;
            await repository.SaveAsync(ct);
            await boardLogService.LogUserAccessChangedAsync(userContext.UserId, request.BoardId, target.Id, target.Email, oldLevel, level, ct);
            return true;
        }
    }
}
