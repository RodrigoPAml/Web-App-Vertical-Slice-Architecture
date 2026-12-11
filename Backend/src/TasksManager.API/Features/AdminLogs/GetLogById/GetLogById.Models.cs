using MediatR;
using TasksManager.Shared.Common;
using TasksManager.Database.Enums;

namespace TasksManager.API.Features.AdminLogs.GetLogById
{
    public class GetLogByIdQuery : IRequest<Response<AdminLogDetailResponse>>
    {
        public long Id { get; set; }
    }

    public class AdminLogDetailResponse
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
        public List<AdminLogDetailItemResponse> Details { get; set; }
    }

    public class AdminLogDetailItemResponse
    {
        public long Id { get; set; }
        public string Details { get; set; }
        public string DetailsDataType { get; set; }
    }
}
