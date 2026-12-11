using MediatR;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Boards.UpdateStep
{
    public class UpdateStepCommand : IRequest<Response<bool>>
    {
        // Set from the route.
        public long BoardId { get; set; }
        public long StepId { get; set; }
        public string Name { get; set; }
    }
}
