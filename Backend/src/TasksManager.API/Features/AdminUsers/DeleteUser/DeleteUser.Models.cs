using MediatR;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.AdminUsers.DeleteUser
{
    public class DeleteUserCommand : IRequest<Response<bool>>
    {
        public Guid Id { get; set; }
    }
}
