using MediatR;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Boards.DeleteStep
{
    public class DeleteStepCommand : IRequest<Response<bool>>
    {
        public long BoardId { get; set; }
        public long StepId { get; set; }
    }
}
