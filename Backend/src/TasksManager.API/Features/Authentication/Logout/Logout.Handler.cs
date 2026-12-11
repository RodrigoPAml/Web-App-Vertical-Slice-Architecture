using MediatR;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Authentication.Logout
{
    public class LogoutHandler(LogoutRepository repository) : IRequestHandler<LogoutCommand, Response<bool>>
    {
        public async Task<Response<bool>> Handle(LogoutCommand request, CancellationToken ct)
        {
            await repository.RevokeAsync(request.Jti, request.UserId, request.ExpiresAt, ct);
            return true;
        }
    }
}
