namespace UserAuthenticationApplication.Wrapper;

public class ApiResponseWrapper<T>
{
    public ResponseType Status { get; set; }
    public T? Data { get; set; }
    public MessageType? MessageType { get; set; }
    public string? Message { get; set; }
}

public enum MessageType
{
    Success = 1,
    Error = -1,
    Info = 3,
    Warning = 4,
}

public enum ResponseType
{
    Success = 1,
    Error = 2,
}