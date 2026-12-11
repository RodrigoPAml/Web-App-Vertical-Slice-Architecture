using MediatR;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Boards.ReorderSteps
{
    public class ReorderStepsCommand : IRequest<Response<bool>>
    {
        // Set from the route.
        public long BoardId { get; set; }

        // Every step of the board, in the new order.
        public List<long> StepIds { get; set; }
    }
}
