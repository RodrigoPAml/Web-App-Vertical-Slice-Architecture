using MediatR;
using TasksManager.Database.Enums;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Boards.GetMyBoards
{
    public record GetMyBoardsQuery : IRequest<Response<List<BoardOptionResponse>>>;

    public class BoardOptionResponse
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public BoardAccessLevelEnum AccessLevel { get; set; }
        public int TaskCount { get; set; }
    }
}
