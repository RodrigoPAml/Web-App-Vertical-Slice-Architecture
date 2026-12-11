using System.Text.Json.Serialization;
using MediatR;
using TasksManager.Database.Enums;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.AdminUsers.UpdateUser
{
    public class UpdateUserCommand : IRequest<Response<bool>>
    {
        [JsonIgnore]
        public Guid Id { get; set; }

        public string Name { get; set; }
        public string Email { get; set; }
        public UserProfileEnum Profile { get; set; }
        public bool Active { get; set; }

        // Optional: only sent to reset the user's password.
        public string NewPassword { get; set; }
    }
}
