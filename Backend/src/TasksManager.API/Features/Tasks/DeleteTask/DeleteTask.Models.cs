using MediatR;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Tasks.DeleteTask
{
    public class DeleteTaskCommand : IRequest<Response<bool>>
    {
        public long BoardId { get; set; }
        public long TaskId { get; set; }
    }
}
