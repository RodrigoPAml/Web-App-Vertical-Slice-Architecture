using System.Text.Json.Serialization;
using MediatR;
using TasksManager.Database.Enums;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Boards.SetBoardAccess
{
    public class SetBoardAccessCommand : IRequest<Response<bool>>
    {
        [JsonIgnore]
        public long BoardId { get; set; }

        [JsonIgnore]
        public Guid UserId { get; set; }

        // Null removes the user's access to the board.
        public BoardAccessLevelEnum? AccessLevel { get; set; }
    }
}
