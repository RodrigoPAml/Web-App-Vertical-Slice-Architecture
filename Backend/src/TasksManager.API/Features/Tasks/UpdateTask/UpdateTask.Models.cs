using MediatR;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Tasks.UpdateTask
{
    // Replaces the editable fields: a null description, assignee or due date clears it.
    public class UpdateTaskCommand : IRequest<Response<bool>>
    {
        // Set from the route.
        public long BoardId { get; set; }
        public long TaskId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public Guid? AssigneeId { get; set; }
        public DateOnly? DueDate { get; set; }
    }
}
