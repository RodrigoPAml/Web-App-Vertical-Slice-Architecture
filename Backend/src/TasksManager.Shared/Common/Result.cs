namespace TasksManager.Shared.Common
{
    public class Result
    {
        protected Result(bool success, string message)
        {
            Success = success;
            Message = message;
        }

        public bool Success { get; }
        public string Message { get; }

        public static Result Ok() => new(true, string.Empty);
        public static Result Error(string message) => new(false, message);
    }

    public class Result<T> : Result
    {
        public T Data { get; }

        private Result(T value) : base(true, string.Empty) => Data = value;
        private Result(string message) : base(false, message) => Data = default;
        
        public static Result<T> Ok(T value) => new(value);
        public new static Result<T> Error(string message) => new(message);

        public static implicit operator Result<T>(T value) => Ok(value);
    }
}
