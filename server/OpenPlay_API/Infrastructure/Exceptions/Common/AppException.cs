using Microsoft.AspNetCore.Mvc;

namespace OpenPlay_API.Infrastructure.Exceptions.Common;

public abstract class AppException(string message) : Exception(message)
{
    public abstract int StatusCode { get; }
    public abstract string Title { get; }
    public abstract string Type { get; }

    public virtual ProblemDetails ToProblemDetails()
    {
        return new ProblemDetails
        {
            Title = Title,
            Status = StatusCode,
            Detail = Message,
            Type = Type
        };
    }
}
