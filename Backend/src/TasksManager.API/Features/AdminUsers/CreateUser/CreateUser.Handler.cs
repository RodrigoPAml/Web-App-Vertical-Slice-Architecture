using MediatR;
using TasksManager.API.Services;
using TasksManager.Database.Entities;
using TasksManager.Shared.Common;
using TasksManager.Shared.Services.Logging.EntityLogs;
using TasksManager.Shared.Services.Security;

namespace TasksManager.API.Features.AdminUsers.CreateUser
{
    public class CreateUserHandler(
        CreateUserRepository repository,
        UserContext userContext,
        HashService hashService,
        UserLogService userLogService)
        : IRequestHandler<CreateUserCommand, Response<CreateUserResponse>>
    {
        public async Task<Response<CreateUserResponse>> Handle(CreateUserCommand request, CancellationToken ct)
        {
            if (!await userContext.IsAdmin())
                return Response<CreateUserResponse>.Error("Not allowed.", 403);

            var email = request.Email.Trim();

            if (await repository.EmailExistsAsync(email, ct))
                return Response<CreateUserResponse>.Error("This email is already in use.", 400);

            var now = DateTime.UtcNow;
            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = request.Name.Trim(),
                Email = email,
                Password = hashService.Hash(request.Password),
                Profile = (int)request.Profile,
                Active = request.Active,
                CreatedAt = now,
                CreatedBy = userContext.UserId,
                UpdatedAt = now,
                UpdatedBy = userContext.UserId,
            };

            await repository.AddAsync(user, ct);

            await userLogService.LogCreatedAsync(userContext.UserId, user.Id, user.Name, user.Email, request.Profile, ct);

            return new CreateUserResponse { Id = user.Id };
        }
    }
}
