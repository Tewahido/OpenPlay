using OpenPlay_API.Infrastructure.Exceptions.Common;

namespace OpenPlay_API.Infrastructure.Exceptions.CustomExceptions;

public sealed class ValidationException(string message) : AppException(message)
{
    public override int StatusCode => StatusCodes.Status400BadRequest;

    public override string Title => "Bad Request";

    public override string Type => "https://httpstatuses.com/400";
}
