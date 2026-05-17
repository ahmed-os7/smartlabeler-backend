using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using SmartLabeler.Shared.Exceptions.CustomExceptions;
using SmartLabeler.Shared.Responses.ApiResponses;
using System.Net;
using System.Text.Json;

namespace SmartLabeler.Infrastructure.Presentation.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        var response = new ApiResponse<string>();

        switch (exception)
        {
            case BaseException e:
                context.Response.StatusCode = e.StatusCode;
                response.Message = e.Message;
                response.Errors = e.Errors;
                break;
            default:
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                response.Message = "Internal Server Error from the custom middleware.";
                break;
        }

        var result = JsonSerializer.Serialize(response);
        return context.Response.WriteAsync(result);
    }
}
