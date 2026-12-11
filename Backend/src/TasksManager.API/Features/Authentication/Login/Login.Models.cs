using MediatR;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Authentication.Login
{
    public class LoginCommand : IRequest<Response<string>>
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}