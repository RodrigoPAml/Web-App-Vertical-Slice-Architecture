using MediatR;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Tasks.MoveTask
{
    public class MoveTaskCommand : IRequest<Response<bool>>
    {
        // Set from the route.
        public long BoardId { get; set; }
        public long TaskId { get; set; }

        // The step the task goes to. It must belong to the same board.
        public long StepId { get; set; }

        // Where it lands in that step, 0 = top. Null puts it at the end.
        public int? Index { get; set; }
    }
}
