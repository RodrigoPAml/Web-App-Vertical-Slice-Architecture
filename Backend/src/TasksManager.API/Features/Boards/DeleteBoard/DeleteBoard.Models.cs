using MediatR;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Boards.DeleteBoard
{
    public class DeleteBoardCommand : IRequest<Response<bool>>
    {
        public long BoardId { get; set; }
    }
}
