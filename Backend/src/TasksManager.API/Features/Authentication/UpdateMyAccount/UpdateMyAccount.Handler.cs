using MediatR;
using TasksManager.API.Services;
using TasksManager.Shared.Common;
using TasksManager.Shared.Services.Logging.EntityLogs;
using TasksManager.Shared.Services.Security;

namespace TasksManager.API.Features.Authentication.UpdateMyAccount
{
    public class UpdateMyAccountHandler(
        UpdateMyAccountRepository repository,
        UserContext userContext,
        HashService hashService,
        UserLogService userLogService)
        : IRequestHandler<UpdateMyAccountCommand, Response<bool>>
    {
        public async Task<Response<bool>> Handle(UpdateMyAccountCommand request, CancellationToken ct)
        {
            if (!await userContext.IsValidUser())
                return Response<bool>.Error("Not allowed.", 403);

            var user = await repository.GetUserAsync(userContext.UserId.Value, ct);

            if (user is null)
                return Response<bool>.Error("User not found.", 404);

            var isChangingPassword = !string.IsNullOrEmpty(request.NewPassword);

            if (isChangingPassword && !hashService.Verify(request.CurrentPassword, user.Password))
                return Response<bool>.Error("Current password is incorrect.", 400);

            var oldName = user.Name;
            var newName = request.Name.Trim();

            user.Name = newName;
            if (isChangingPassword)
                user.Password = hashService.Hash(request.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;
            user.UpdatedBy = user.Id;

            await repository.SaveAsync(ct);

            await userLogService.LogSelfUpdatedAsync(user.Id, oldName, newName, isChangingPassword, ct);

            return true;
        }
    }
}
