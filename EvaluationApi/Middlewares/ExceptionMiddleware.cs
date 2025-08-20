using Microsoft.AspNetCore.Http;
using Serilog;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(httpContext, ex);
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        HttpStatusCode statusCode;
        string message;

        switch (exception)
        {
            case ArgumentNullException:
            case ArgumentException:
                statusCode = HttpStatusCode.BadRequest;
                message = exception.Message;
                break;

            case UnauthorizedAccessException:
                statusCode = HttpStatusCode.Unauthorized;
                message = "Unauthorized access.";
                break;

            case KeyNotFoundException:
                statusCode = HttpStatusCode.NotFound;
                message = "Resource not found.";
                break;

            case InvalidOperationException:
                statusCode = HttpStatusCode.BadRequest;
                message = exception.Message;
                break;

            case NotImplementedException:
                statusCode = HttpStatusCode.NotImplemented;
                message = "This feature is not implemented.";
                break;

            case TimeoutException:
                statusCode = HttpStatusCode.RequestTimeout;
                message = "The request timed out.";
                break;

            case FormatException:
                statusCode = HttpStatusCode.BadRequest;
                message = "Invalid format.";
                break;

            case OverflowException:
                statusCode = HttpStatusCode.BadRequest;
                message = "Numeric overflow occurred.";
                break;

            case OperationCanceledException:
                statusCode = HttpStatusCode.RequestTimeout;
                message = "The operation was cancelled.";
                break;

            default:
                statusCode = HttpStatusCode.InternalServerError;
                message = "Internal Server Error. Please contact support.";
                break;
        }

        context.Response.StatusCode = (int)statusCode;

        var result = JsonSerializer.Serialize(new
        {
            StatusCode = context.Response.StatusCode,
            Message = message
        });

        return context.Response.WriteAsync(result);
    }
}
