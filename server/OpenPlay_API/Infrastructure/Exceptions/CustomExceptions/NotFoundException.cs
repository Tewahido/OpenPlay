using OpenPlay_API.Infrastructure.Exceptions.Common;

namespace OpenPlay_API.Infrastructure.Exceptions.CustomExceptions;

public sealed class NotFoundException(string message) : AppException(message)
{
    public override int StatusCode => StatusCodes.Status404NotFound;

    public override string Title => "Not Found";

    public override string Type => "https://httpstatuses.com/404";
}
