namespace SmartLabeler.Shared.Responses.ApiResponses;

public class ApiResponse<T>
{
    public bool Succeeded { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<string>? Errors { get; set; } = new();
    public T? Data { get; set; }

    public ApiResponse() { }
    public ApiResponse(T data, string message = "")
    {
        Succeeded = true;
        Message = message;
        Data = data;
    }
    
    public static ApiResponse<T> Success(T data, string message = "") => new(data, message);
    public static ApiResponse<T> Fail(string message, List<string>? errors = null) => new() { Succeeded = false, Message = message, Errors = errors };
}
