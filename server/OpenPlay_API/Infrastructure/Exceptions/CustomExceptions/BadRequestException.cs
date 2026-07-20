using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;

namespace OpenPlay_API.Infrastructure.Exceptions.CustomExceptions;

public sealed class BadRequestException : Exception
{
    public IReadOnlyCollection<ValidationFailure> Errors { get; }

    public BadRequestException(IEnumerable<ValidationFailure> failures)
    {
        Errors = failures.ToList();
    }

    public ProblemDetails ToProblemDetails()
    {
        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Bad Request",
            Type = "https://httpstatuses.com/400"
        };

        var groupedErrors = Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.ErrorMessage).ToArray()
            );

        problem.Extensions["errors"] = groupedErrors;

        return problem;
    }
}