using MediatR;
using TasksManager.Shared.Common;
using TasksManager.Database.Enums;

namespace TasksManager.API.Features.AdminLogs.GetLogsPaged
{
    public enum LogSortEnum
    {
        CreatedAtDesc = 1,
        CreatedAtAsc = 2,
    }

    public class GetLogsPagedQuery : IRequest<Response<PagedResponse<AdminLogListResponse>>>
    {
        // Constructor with optional parameters so [AsParameters] treats every query-string value as optional.
        public GetLogsPagedQuery(
            int page = 1,
            int pageSize = 10,
            string search = null,
            LogSeverityEnum? severity = null,
            LogTypeEnum? type = null,
            LogSubTypeEnum? subType = null,
            Guid? responsibleId = null,
            Guid? affectedUserId = null,
            long? affectedBoardId = null,
            long? affectedTaskId = null,
            DateTime? createdFrom = null,
            DateTime? createdTo = null,
            LogSortEnum sort = LogSortEnum.CreatedAtDesc)
        {
            Page = page;
            PageSize = pageSize;
            Search = search;
            Severity = severity;
            Type = type;
            SubType = subType;
            ResponsibleId = responsibleId;
            AffectedUserId = affectedUserId;
            AffectedBoardId = affectedBoardId;
            AffectedTaskId = affectedTaskId;
            CreatedFrom = createdFrom;
            CreatedTo = createdTo;
            Sort = sort;
        }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Search { get; set; }
        public LogSeverityEnum? Severity { get; set; }
        public LogTypeEnum? Type { get; set; }
        public LogSubTypeEnum? SubType { get; set; }
        public Guid? ResponsibleId { get; set; }
        public Guid? AffectedUserId { get; set; }
        public long? AffectedBoardId { get; set; }
        public long? AffectedTaskId { get; set; }
        public DateTime? CreatedFrom { get; set; }
        public DateTime? CreatedTo { get; set; }
        public LogSortEnum Sort { get; set; } = LogSortEnum.CreatedAtDesc;
    }

    public class AdminLogListResponse
    {
        public long Id { get; set; }
        public LogSeverityEnum Severity { get; set; }
        public LogTypeEnum Type { get; set; }
        public LogSubTypeEnum SubType { get; set; }
        public string Message { get; set; }
        public Guid? ResponsibleId { get; set; }
        public string ResponsibleName { get; set; }
        public Guid? AffectedUserId { get; set; }
        public string AffectedUserName { get; set; }
        public long? AffectedBoardId { get; set; }
        public string AffectedBoardName { get; set; }
        public long? AffectedTaskId { get; set; }
        public string AffectedTaskTitle { get; set; }
        public string IpAddress { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool HasDetails { get; set; }
    }
}
