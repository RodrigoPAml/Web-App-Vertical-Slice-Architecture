using MediatR;
using TasksManager.API.Services;
using TasksManager.Database.Enums;
using TasksManager.Shared.Common;
using TasksManager.Shared.Services.Logging.EntityLogs;
using TasksManager.Shared.Services.Security;

namespace TasksManager.API.Features.AdminUsers.UpdateUser
{
    public class UpdateUserHandler(
        UpdateUserRepository repository,
        UserContext userContext,
        HashService hashService,
        UserLogService userLogService)
        : IRequestHandler<UpdateUserCommand, Response<bool>>
    {
        public async Task<Response<bool>> Handle(UpdateUserCommand request, CancellationToken ct)
        {
            if (!await userContext.IsAdmin())
                return Response<bool>.Error("Not allowed.", 403);

            var user = await repository.GetUserAsync(request.Id, ct);

            if (user is null)
                return Response<bool>.Error("User not found.", 404);

            // An admin cannot demote or deactivate themselves (avoids locking everyone out).
            if (user.Id == userContext.UserId)
            {
                if (request.Profile != UserProfileEnum.Admin)
                    return Response<bool>.Error("You cannot remove your own admin profile.", 400);
                if (!request.Active)
                    return Response<bool>.Error("You cannot deactivate your own account.", 400);
            }

            var email = request.Email.Trim();

            if (await repository.EmailTakenAsync(email, user.Id, ct))
                return Response<bool>.Error("This email is already in use.", 400);

            var oldName = user.Name;
            var oldEmail = user.Email;
            var oldProfile = (UserProfileEnum)user.Profile;
            var oldActive = user.Active;
            var isChangingPassword = !string.IsNullOrEmpty(request.NewPassword);

            user.Name = request.Name.Trim();
            user.Email = email;
            user.Profile = (int)request.Profile;
            user.Active = request.Active;
            if (isChangingPassword)
                user.Password = hashService.Hash(request.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;
            user.UpdatedBy = userContext.UserId;

            await repository.SaveAsync(ct);

            await userLogService.LogUpdatedAsync(
                userContext.UserId, user.Id,
                oldName, user.Name,
                oldEmail, user.Email,
                oldProfile, request.Profile,
                oldActive, user.Active,
                isChangingPassword, ct);

            return true;
        }
    }
}
