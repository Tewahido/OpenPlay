using OpenPlay_API.Infrastructure.Exceptions.Common;

namespace OpenPlay_API.Infrastructure.Exceptions.CustomExceptions;

public sealed class ConflictException(string message) : AppException(message)
{
    public override int StatusCode => StatusCodes.Status409Conflict;

    public override string Title => "Conflict";

    public override string Type => "https://httpstatuses.com/409";
}
