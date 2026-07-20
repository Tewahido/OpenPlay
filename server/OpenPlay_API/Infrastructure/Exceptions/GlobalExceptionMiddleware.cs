using Microsoft.AspNetCore.Mvc;
using OpenPlay_API.Infrastructure.Exceptions.Common;
using OpenPlay_API.Infrastructure.Exceptions.CustomExceptions;

namespace OpenPlay_API.Infrastructure.Exceptions;

public class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);

            var problem = MapException(ex);

            context.Response.StatusCode = problem.Status ?? 500;
            context.Response.ContentType = "application/problem+json";

            await context.Response.WriteAsJsonAsync(problem);
        }
    }

    private static ProblemDetails MapException(Exception ex)
    {
        return ex switch
        {
            AppException appEx => appEx.ToProblemDetails(),
            BadRequestException badRequest => badRequest.ToProblemDetails(),

            _ => new ProblemDetails
            {
                Title = "Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "An unexpected error occurred",
                Type = "https://httpstatuses.com/500"
            }
        };
    }
}
