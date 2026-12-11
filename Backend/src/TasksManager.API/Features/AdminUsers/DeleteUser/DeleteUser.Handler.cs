using MediatR;
using TasksManager.API.Services;
using TasksManager.Shared.Common;
using TasksManager.Shared.Services.Logging.EntityLogs;

namespace TasksManager.API.Features.AdminUsers.DeleteUser
{
    public class DeleteUserHandler(
        DeleteUserRepository repository,
        UserContext userContext,
        UserLogService userLogService)
        : IRequestHandler<DeleteUserCommand, Response<bool>>
    {
        public async Task<Response<bool>> Handle(DeleteUserCommand request, CancellationToken ct)
        {
            if (!await userContext.IsAdmin())
                return Response<bool>.Error("Not allowed.", 403);

            if (request.Id == userContext.UserId)
                return Response<bool>.Error("You cannot delete your own account.", 400);

            var user = await repository.GetUserAsync(request.Id, ct);

            if (user is null)
                return Response<bool>.Error("User not found.", 404);

            // Soft delete. Deactivating too keeps any older token from working.
            user.Deleted = true;
            user.Active = false;
            user.UpdatedAt = DateTime.UtcNow;
            user.UpdatedBy = userContext.UserId;

            await repository.SaveAsync(ct);

            await userLogService.LogDeletedAsync(userContext.UserId, user.Id, user.Name, ct);

            return true;
        }
    }
}
