using MediatR;
using TasksManager.Database.Enums;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Boards.GetBoardTasks
{
    public class GetBoardTasksQuery : IRequest<Response<BoardTasksResponse>>
    {
        public long BoardId { get; set; }
    }

    public class BoardTasksResponse
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public BoardAccessLevelEnum AccessLevel { get; set; }
        public List<BoardStepResponse> Steps { get; set; }
    }

    public class BoardStepResponse
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public int Order { get; set; }
        public List<BoardTaskResponse> Tasks { get; set; }
    }

    public class BoardTaskResponse
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public Guid? AssigneeId { get; set; }
        public string AssigneeName { get; set; }
        public DateOnly? DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
