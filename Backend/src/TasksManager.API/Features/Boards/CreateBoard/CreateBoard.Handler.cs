using MediatR;
using TasksManager.API.Services;
using TasksManager.Database.Enums;
using TasksManager.Shared.Common;
using TasksManager.Shared.Services.Logging.EntityLogs;

namespace TasksManager.API.Features.Boards.CreateBoard
{
    public class CreateBoardHandler(CreateBoardRepository repository, UserContext userContext, BoardLogService boardLogService)
        : IRequestHandler<CreateBoardCommand, Response<CreateBoardResponse>>
    {
        // Every new board starts with these steps, so it is usable right away.
        private static readonly string[] DefaultSteps = ["To do", "In progress", "Done"];

        public async Task<Response<CreateBoardResponse>> Handle(CreateBoardCommand request, CancellationToken ct)
        {
            if (!await userContext.IsValidUser())
                return Response<CreateBoardResponse>.Error("Not allowed.", 403);

            var name = request.Name.Trim();
            var description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();

            var board = await repository.CreateAsync(userContext.UserId.Value, name, description, DefaultSteps, ct);

            await boardLogService.LogCreatedAsync(userContext.UserId, board.Id, new BoardLogSnapshot(board.Name, board.Description), DefaultSteps, ct);

            return Response<CreateBoardResponse>.Ok(new CreateBoardResponse
            {
                Id = board.Id,
                Name = board.Name,
                Description = board.Description,
                AccessLevel = BoardAccessLevelEnum.Write,
            }, 201);
        }
    }
}
