using MediatR;
using TasksManager.Database.Enums;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Boards.CreateBoard
{
    public class CreateBoardCommand : IRequest<Response<CreateBoardResponse>>
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class CreateBoardResponse
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public BoardAccessLevelEnum AccessLevel { get; set; }
        public int TaskCount { get; set; }
    }
}
