namespace AuthTask.DTOs
{
    public class OperationResult
    {
        public bool Success { get; set; }
        public ErrorKind Error { get; set; }
        public string Message { get; set; } = string.Empty;
        public static OperationResult Ok(string message = "") 
            => new() { Success = true, Message = message };
        public static OperationResult Fail(ErrorKind error, string message) 
            => new() { Success = false, Error = error, Message = message };
    }

    public class OperationResult<T>: OperationResult
    {
        public T? Value { get; init; }

        public new static OperationResult<T> Fail(ErrorKind error, string message)
            => new() { Success = false, Error = error, Message = message };

        public new static OperationResult<T> Ok(T value, string message = "")
            => new() { Success = true, Value = value, Message = message };)
    }

}
