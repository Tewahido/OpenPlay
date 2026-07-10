using OpenPlay_API.Infrastructure.Exceptions.Common;

namespace OpenPlay_API.Infrastructure.Exceptions.CustomExceptions;

public sealed class RequestValidationException(IEnumerable<ValidationFailure> failures): AppException("One or more validation errors occurred.")
{
    public IReadOnlyCollection<ValidationFailure> Errors { get; } = failures.ToList();
    public override int StatusCode => StatusCodes.Status400BadRequest;

    public override string Title => "Bad Request";

    public override string Type => "https://httpstatuses.com/400";
}

public class ValidationFailure
{
    public string PropertyName { get; }
    public string ErrorMessage { get; }
    public object? AttemptedValue { get; }
    public string ErrorCode { get; }
}
