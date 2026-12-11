using MediatR;
using TasksManager.Shared.Common;
using TasksManager.API.Services;
using TasksManager.Database.Enums;

namespace TasksManager.API.Features.AdminLogs.GetLogsPaged
{
    public class GetLogsPagedHandler(GetLogsPagedRepository repository, UserContext userContext)
        : IRequestHandler<GetLogsPagedQuery, Response<PagedResponse<AdminLogListResponse>>>
    {
        public async Task<Response<PagedResponse<AdminLogListResponse>>> Handle(GetLogsPagedQuery request, CancellationToken ct)
        {
            if (!await userContext.IsAdmin())
                return Response<PagedResponse<AdminLogListResponse>>.Error("Not allowed.", 403);

            var (items, total) = await repository.GetPagedAsync(request, ct);

            var idsWithDetails = items.Count > 0
                ? await repository.GetLogIdsWithDetailsAsync(items.Select(l => l.Id), ct)
                : [];

            var response = new PagedResponse<AdminLogListResponse>
            {
                Items = items.Select(l => new AdminLogListResponse
                {
                    Id = l.Id,
                    Severity = (LogSeverityEnum)l.Severity,
                    Type = (LogTypeEnum)l.Type,
                    SubType = (LogSubTypeEnum)l.SubType,
                    Message = l.Message,
                    ResponsibleId = l.ResponsibleId,
                    ResponsibleName = l.Responsible?.Name,
                    AffectedUserId = l.AffectedUserId,
                    AffectedUserName = l.AffectedUser?.Name,
                    AffectedBoardId = l.AffectedBoardId,
                    AffectedBoardName = l.AffectedBoard?.Name,
                    AffectedTaskId = l.AffectedTaskId,
                    AffectedTaskTitle = l.AffectedTask?.Title,
                    IpAddress = l.IpAddress,
                    CreatedAt = l.CreatedAt,
                    HasDetails = idsWithDetails.Contains(l.Id),
                }).ToList(),
                Total = total,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalPages = (int)Math.Ceiling((double)total / request.PageSize),
            };

            return response;
        }
    }
}
