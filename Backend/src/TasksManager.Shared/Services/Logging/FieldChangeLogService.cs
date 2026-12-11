using TasksManager.Database.Enums;
using TasksManager.Shared.Services.Logging.Models;

namespace TasksManager.Shared.Services.Logging
{
    /// <summary>
    /// Builds field-level change logs (insert / modified) on top of <see cref="LogService"/>.
    /// Sensitive fields never have their values stored.
    /// </summary>
    public class FieldChangeLogService(LogService logService)
    {
        public Task LogCreateAsync(
            LogTypeEnum type,
            LogSubTypeEnum subType,
            string message,
            Guid? responsibleId,
            IEnumerable<LogFieldInput> fields,
            LogTarget target = null,
            LogSeverityEnum severity = LogSeverityEnum.Info,
            CancellationToken ct = default)
        {
            var changes = fields.ToDictionary(f => f.Key, f => new LogFieldChange
            {
                FriendlyName = f.FriendlyName,
                Status = LogFieldChangeStatus.Insert,
                NewValue = f.Sensitive ? null : f.NewValue,
            });

            return CreateAsync(type, subType, message, responsibleId, changes, target, severity, ct);
        }

        public Task LogUpdateAsync(
            LogTypeEnum type,
            LogSubTypeEnum subType,
            string message,
            Guid? responsibleId,
            IEnumerable<LogFieldInput> fields,
            LogTarget target = null,
            LogSeverityEnum severity = LogSeverityEnum.Info,
            CancellationToken ct = default)
        {
            var changes = new Dictionary<string, LogFieldChange>();

            foreach (var field in fields)
            {
                var changed = field.Changed ?? !Equals(field.OldValue, field.NewValue);
                if (!changed)
                    continue;

                changes[field.Key] = new LogFieldChange
                {
                    FriendlyName = field.FriendlyName,
                    Status = LogFieldChangeStatus.Modified,
                    OldValue = field.Sensitive ? null : field.OldValue,
                    NewValue = field.Sensitive ? null : field.NewValue,
                };
            }

            return CreateAsync(type, subType, message, responsibleId, changes, target, severity, ct);
        }

        private Task CreateAsync(
            LogTypeEnum type,
            LogSubTypeEnum subType,
            string message,
            Guid? responsibleId,
            Dictionary<string, LogFieldChange> changes,
            LogTarget target,
            LogSeverityEnum severity,
            CancellationToken ct) =>
            logService.CreateAsync(new CreateLogModel
            {
                Severity = severity,
                Type = type,
                SubType = subType,
                Message = message,
                ResponsibleId = responsibleId,
                AffectedUserId = target?.UserId,
                AffectedBoardId = target?.BoardId,
                AffectedTaskId = target?.TaskId,
                DetailsData = changes,
                DetailsDataType = nameof(LogFieldChange),
            }, ct);
    }
}
