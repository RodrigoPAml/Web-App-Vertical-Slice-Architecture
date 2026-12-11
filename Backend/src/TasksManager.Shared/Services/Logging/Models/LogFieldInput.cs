namespace TasksManager.Shared.Services.Logging.Models
{
    public class LogFieldInput
    {
        public string Key { get; set; }
        public string FriendlyName { get; set; }
        public bool Sensitive { get; set; }
        public object OldValue { get; set; }
        public object NewValue { get; set; }
        public bool? Changed { get; set; }
    }
}
