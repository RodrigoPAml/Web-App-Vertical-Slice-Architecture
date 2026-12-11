using MediatR;
using TasksManager.Shared.Common;

namespace TasksManager.API.Features.AdminHttpRequestLogs.GetHttpRequestLogsPaged
{
    public enum HttpRequestLogSortEnum
    {
        CreatedAtDesc = 1,
        CreatedAtAsc = 2,
        DurationMsDesc = 3,
        DurationMsAsc = 4,
    }

    public class GetHttpRequestLogsPagedQuery : IRequest<Response<PagedResponse<HttpRequestLogListResponse>>>
    {
        // Constructor with optional parameters so [AsParameters] treats every query-string value as optional.
        public GetHttpRequestLogsPagedQuery(
            int page = 1,
            int pageSize = 10,
            string search = null,
            string method = null,
            int? statusCode = null,
            Guid? userId = null,
            DateTime? createdFrom = null,
            DateTime? createdTo = null,
            HttpRequestLogSortEnum sort = HttpRequestLogSortEnum.CreatedAtDesc)
        {
            Page = page;
            PageSize = pageSize;
            Search = search;
            Method = method;
            StatusCode = statusCode;
            UserId = userId;
            CreatedFrom = createdFrom;
            CreatedTo = createdTo;
            Sort = sort;
        }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Search { get; set; }
        public string Method { get; set; }
        public int? StatusCode { get; set; }
        public Guid? UserId { get; set; }
        public DateTime? CreatedFrom { get; set; }
        public DateTime? CreatedTo { get; set; }
        public HttpRequestLogSortEnum Sort { get; set; } = HttpRequestLogSortEnum.CreatedAtDesc;
    }

    public class HttpRequestLogListResponse
    {
        public long Id { get; set; }
        public string Method { get; set; }
        public string Path { get; set; }
        public string QueryParams { get; set; }
        public string UserEmail { get; set; }
        public Guid? UserId { get; set; }
        public int StatusCode { get; set; }
        public int DurationMs { get; set; }
        public string Ip { get; set; }
        public string Origin { get; set; }
        public string Error { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
