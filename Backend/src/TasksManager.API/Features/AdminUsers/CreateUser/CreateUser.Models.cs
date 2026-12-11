using MediatR;
using TasksManager.Database.Enums;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.AdminUsers.CreateUser
{
    public class CreateUserCommand : IRequest<Response<CreateUserResponse>>
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public UserProfileEnum Profile { get; set; }
        public bool Active { get; set; } = true;
    }

    public class CreateUserResponse
    {
        public Guid Id { get; set; }
    }
}
