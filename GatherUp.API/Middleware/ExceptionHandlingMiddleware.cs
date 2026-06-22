using GatherUp.Core.Exceptions;
using System.Text.Json;

namespace GatherUp.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        var (statusCode, message) = ex switch
        {
            NotFoundException e         => (StatusCodes.Status404NotFound, e.Message),
            InvalidInputException e     => (StatusCodes.Status400BadRequest, e.Message),
            DuplicateEntityException e  => (StatusCodes.Status409Conflict, e.Message),
            LockedReceiptException e    => (StatusCodes.Status400BadRequest, e.Message),
            _                          => (StatusCodes.Status500InternalServerError, "אירעה שגיאה פנימית בשרת.")
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var body = JsonSerializer.Serialize(new { error = message });
        return context.Response.WriteAsync(body);
    }
}
