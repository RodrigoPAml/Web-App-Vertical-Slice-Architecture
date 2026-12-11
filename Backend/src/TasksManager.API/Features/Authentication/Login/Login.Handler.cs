using MediatR;
using TasksManager.Database.Enums;
using TasksManager.Shared.Common;
using TasksManager.Shared.Services.Logging;
using TasksManager.Shared.Services.Logging.Models;
using TasksManager.Shared.Services.Security;

namespace TasksManager.API.Features.Authentication.Login
{
    public class LoginHandler(LoginRepository repository, HashService hashService, JwtService jwtService, LogService logService)
        : IRequestHandler<LoginCommand, Response<string>>
    {
        public async Task<Response<string>> Handle(LoginCommand request, CancellationToken ct)
        {
            var user = await repository.GetByEmailAsync(request.Email, ct);

            if (user == null || !hashService.Verify(request.Password, user.Password))
                return Response<string>.Error("Invalid credentials.", 400);

            if (!user.Active)
                return Response<string>.Error("Inactive user. Contact the administrator.", 403);

            var token = jwtService.GenerateToken(new()
            {
                Id = user.Id.ToString(),
                Name = user.Name,
                Email = user.Email
            });

            await logService.CreateAsync(new CreateLogModel
            {
                Severity = LogSeverityEnum.Info,
                Type = LogTypeEnum.Authentication,
                SubType = LogSubTypeEnum.Login,
                Message = "User logged in",
                ResponsibleId = user.Id,
                AffectedUserId = user.Id,
            }, ct);

            return token;
        }
    }
}
