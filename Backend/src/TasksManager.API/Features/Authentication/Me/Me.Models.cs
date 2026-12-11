using MediatR;
using TasksManager.Database.Enums;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Authentication.Me
{
    public record MeQuery : IRequest<Response<MeResponse>>;

    public class MeResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public UserProfileEnum Profile { get; set; }
        public bool IsAdmin { get; set; }
    }
}
