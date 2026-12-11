using MediatR;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Tasks.CreateTask
{
    public class CreateTaskCommand : IRequest<Response<CreateTaskResponse>>
    {
        public long BoardId { get; set; }
        public long StepId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public Guid? AssigneeId { get; set; }
        public DateOnly? DueDate { get; set; }
    }

    public class CreateTaskResponse
    {
        public long Id { get; set; }
        public long StepId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public Guid? AssigneeId { get; set; }
        public string AssigneeName { get; set; }
        public DateOnly? DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
