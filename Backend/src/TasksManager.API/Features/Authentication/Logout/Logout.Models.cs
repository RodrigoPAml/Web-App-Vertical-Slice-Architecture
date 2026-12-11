using MediatR;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Authentication.Logout
{
    // Built by the endpoint from the claims of the token being used. Nothing comes from the request body.
    public class LogoutCommand : IRequest<Response<bool>>
    {
        public string Jti { get; set; }
        public Guid? UserId { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
