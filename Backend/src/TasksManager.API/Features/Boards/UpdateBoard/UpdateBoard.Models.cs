using MediatR;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Boards.UpdateBoard
{
    public class UpdateBoardCommand : IRequest<Response<bool>>
    {
        // Set from the route.
        public long BoardId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
