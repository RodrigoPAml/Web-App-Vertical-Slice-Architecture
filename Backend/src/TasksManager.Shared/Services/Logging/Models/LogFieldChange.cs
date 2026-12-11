using System.Text.Json.Serialization;

namespace TasksManager.Shared.Services.Logging.Models
{
    public class LogFieldChange
    {
        [JsonPropertyName("friendly_name")]
        public string FriendlyName { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("old_value")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public object OldValue { get; set; }

        [JsonPropertyName("new_value")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public object NewValue { get; set; }
    }

    public static class LogFieldChangeStatus
    {
        public const string Insert = "insert";
        public const string Modified = "modified";
    }
}
