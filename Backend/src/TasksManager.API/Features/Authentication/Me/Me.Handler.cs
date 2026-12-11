using MediatR;
using TasksManager.API.Services;
using TasksManager.Database.Enums;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Authentication.Me
{
    public class MeHandler(MeRepository repository, UserContext userContext) : IRequestHandler<MeQuery, Response<MeResponse>>
    {
        public async Task<Response<MeResponse>> Handle(MeQuery request, CancellationToken ct)
        {
            if (!await userContext.IsValidUser())
                return Response<MeResponse>.Error("Not allowed.", 403);

            var user = await repository.GetUserAsync(userContext.UserId.Value, ct);

            if (user is null)
                return Response<MeResponse>.Error("User not found.", 404);

            return new MeResponse
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Profile = (UserProfileEnum)user.Profile,
                IsAdmin = user.Profile == (int)UserProfileEnum.Admin,
            };
        }
    }
}
