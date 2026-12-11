using MediatR;
using TasksManager.Shared.Common;
using TasksManager.API.Services;

namespace TasksManager.API.Features.AdminHttpRequestLogs.GetHttpRequestLogsPaged
{
    public class GetHttpRequestLogsPagedHandler(GetHttpRequestLogsPagedRepository repository, UserContext userContext)
        : IRequestHandler<GetHttpRequestLogsPagedQuery, Response<PagedResponse<HttpRequestLogListResponse>>>
    {
        public async Task<Response<PagedResponse<HttpRequestLogListResponse>>> Handle(GetHttpRequestLogsPagedQuery request, CancellationToken ct)
        {
            if (!await userContext.IsAdmin())
                return Response<PagedResponse<HttpRequestLogListResponse>>.Error("Not allowed.", 403);

            var (items, total) = await repository.GetPagedAsync(request, ct);

            var response = new PagedResponse<HttpRequestLogListResponse>
            {
                Items = items.Select(l => new HttpRequestLogListResponse
                {
                    Id = l.Id,
                    Method = l.Method,
                    Path = l.Path,
                    QueryParams = l.QueryParams,
                    UserEmail = l.UserEmail,
                    UserId = l.UserId,
                    StatusCode = l.StatusCode,
                    DurationMs = l.DurationMs,
                    Ip = l.Ip,
                    Origin = l.Origin,
                    Error = l.Error,
                    CreatedAt = l.CreatedAt,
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
