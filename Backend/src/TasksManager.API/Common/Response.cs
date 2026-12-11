namespace TasksManager.Shared.Common
{
    public class Response<T>
    {
        public T Data { get; }
        public string Message { get; }
        public bool Success { get; }
        public int Code { get; }

        private Response(T value, bool success, int code)
        {
            Data = value;
            Success = success;
            Code = code;
            Message = string.Empty;
        }
        
        private Response(string message, bool success, int code)
        {
            Message = message;
            Success = success;
            Code = code;
            Data = default;
        }
        
        public static implicit operator Response<T>(T value) => Ok(value);
        
        public static Response<T> Ok(T value, int code = 200) => new(value, true, code);
        public static Response<T> Error(string message, int code = 500) => new(message, false, code);
    }
}