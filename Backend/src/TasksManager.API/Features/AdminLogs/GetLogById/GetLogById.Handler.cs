using MediatR;
using TasksManager.Shared.Common;
using TasksManager.API.Services;
using TasksManager.Database.Enums;

namespace TasksManager.API.Features.AdminLogs.GetLogById
{
    public class GetLogByIdHandler(GetLogByIdRepository repository, UserContext userContext)
        : IRequestHandler<GetLogByIdQuery, Response<AdminLogDetailResponse>>
    {
        public async Task<Response<AdminLogDetailResponse>> Handle(GetLogByIdQuery request, CancellationToken ct)
        {
            if (!await userContext.IsAdmin())
                return Response<AdminLogDetailResponse>.Error("Not allowed.", 403);

            var log = await repository.GetByIdAsync(request.Id, ct);
            if (log is null)
                return Response<AdminLogDetailResponse>.Error("Log not found.", 404);

            return new AdminLogDetailResponse
            {
                Id = log.Id,
                Severity = (LogSeverityEnum)log.Severity,
                Type = (LogTypeEnum)log.Type,
                SubType = (LogSubTypeEnum)log.SubType,
                Message = log.Message,
                ResponsibleId = log.ResponsibleId,
                ResponsibleName = log.Responsible?.Name,
                AffectedUserId = log.AffectedUserId,
                AffectedUserName = log.AffectedUser?.Name,
                AffectedBoardId = log.AffectedBoardId,
                AffectedBoardName = log.AffectedBoard?.Name,
                AffectedTaskId = log.AffectedTaskId,
                AffectedTaskTitle = log.AffectedTask?.Title,
                IpAddress = log.IpAddress,
                CreatedAt = log.CreatedAt,
                Details = log.LogDetails
                    .OrderBy(d => d.Id)
                    .Select(d => new AdminLogDetailItemResponse
                    {
                        Id = d.Id,
                        Details = d.Details,
                        DetailsDataType = d.DetailsDataType,
                    })
                    .ToList(),
            };
        }
    }
}
