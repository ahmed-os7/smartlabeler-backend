namespace SmartLabeler.Shared.Exceptions.CustomExceptions;

public abstract class BaseException : Exception
{
    public int StatusCode { get; }
    public List<string>? Errors { get; }

    protected BaseException(string message, int statusCode = 500, List<string>? errors = null) : base(message)
    {
        StatusCode = statusCode;
        Errors = errors;
    }
}
