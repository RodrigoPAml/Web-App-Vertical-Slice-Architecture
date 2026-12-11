using TasksManager.Database.Enums;

namespace TasksManager.Shared.Services.Logging.Models
{
    public class CreateLogModel
    {
        public LogSeverityEnum Severity { get; set; } = LogSeverityEnum.Info;
        public LogTypeEnum Type { get; set; } = LogTypeEnum.General;
        public LogSubTypeEnum SubType { get; set; } = LogSubTypeEnum.None;
        public string Message { get; set; }
        public Guid? ResponsibleId { get; set; }
        public Guid? AffectedUserId { get; set; }
        public long? AffectedBoardId { get; set; }
        public long? AffectedTaskId { get; set; }
        public object DetailsData { get; set; }
        public string DetailsDataType { get; set; }
    }
}
