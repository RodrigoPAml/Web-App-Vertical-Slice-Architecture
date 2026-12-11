using MediatR;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Authentication.UpdateMyAccount
{
    public class UpdateMyAccountCommand : IRequest<Response<bool>>
    {
        public string Name { get; set; }

        // Only needed to change the password. Must match the current password.
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
    }
}
