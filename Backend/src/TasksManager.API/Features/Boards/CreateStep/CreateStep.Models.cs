using MediatR;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Boards.CreateStep
{
    public class CreateStepCommand : IRequest<Response<StepResponse>>
    {
        // Set from the route.
        public long BoardId { get; set; }
        public string Name { get; set; }
    }

    public class StepResponse
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public int Order { get; set; }
    }
}
