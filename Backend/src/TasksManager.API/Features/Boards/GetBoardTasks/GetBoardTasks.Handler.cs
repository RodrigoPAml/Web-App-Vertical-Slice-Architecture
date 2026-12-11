using MediatR;
using TasksManager.API.Services;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.Boards.GetBoardTasks
{
    public class GetBoardTasksHandler(GetBoardTasksRepository repository, UserContext userContext)
        : IRequestHandler<GetBoardTasksQuery, Response<BoardTasksResponse>>
    {
        public async Task<Response<BoardTasksResponse>> Handle(GetBoardTasksQuery request, CancellationToken ct)
        {
            if (!await userContext.IsValidUser())
                return Response<BoardTasksResponse>.Error("Not allowed.", 403);

            var accessLevel = await userContext.GetBoardAccessAsync(request.BoardId);
            if (accessLevel is null)
                return Response<BoardTasksResponse>.Error("Not allowed.", 403);

            var board = await repository.GetBoardWithTasksAsync(request.BoardId, ct);
            if (board is null)
                return Response<BoardTasksResponse>.Error("Board not found.", 404);

            return new BoardTasksResponse
            {
                Id = board.Id,
                Name = board.Name,
                Description = board.Description,
                AccessLevel = accessLevel.Value,
                Steps = board.BoardSteps.Select(s => new BoardStepResponse
                {
                    Id = s.Id,
                    Name = s.Name,
                    Order = s.Order,
                    Tasks = s.Tasks.Select(t => new BoardTaskResponse
                    {
                        Id = t.Id,
                        Title = t.Title,
                        Description = t.Description,
                        AssigneeId = t.AssigneeId,
                        AssigneeName = t.Assignee?.Name,
                        DueDate = t.DueDate,
                        CreatedAt = t.CreatedAt,
                        UpdatedAt = t.UpdatedAt,
                    }).ToList(),
                }).ToList(),
            };
        }
    }
}
