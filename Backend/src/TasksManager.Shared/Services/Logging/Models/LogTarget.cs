namespace TasksManager.Shared.Services.Logging.Models
{
    /// <summary>
    /// Entities affected by a log entry. All members are optional.
    /// </summary>
    public record LogTarget(Guid? UserId = null, long? BoardId = null, long? TaskId = null);
}
