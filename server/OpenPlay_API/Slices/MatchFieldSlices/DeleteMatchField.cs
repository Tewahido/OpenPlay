using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OpenPlay_API.Domain.Interfaces;
using OpenPlay_API.Infrastructure.Data;
using OpenPlay_API.Infrastructure.Exceptions.CustomExceptions;
using OpenPlay_API.Slices.Common;
using Swashbuckle.AspNetCore.Annotations;

namespace OpenPlay_API.Slices.MatchFieldSlices;

public record DeleteMatchFieldCommand(
    [property: SwaggerSchema(Description = "MatchFieldId of the MatchField to be deleted", Nullable = false)]
    Guid Id
) : IRequest;

public class DeleteMatchFieldHandler(OpenPlayDbContext context)
    : IRequestHandler<DeleteMatchFieldCommand>
{
    public async Task<Unit> Handle(DeleteMatchFieldCommand request, CancellationToken cancellationToken)
    {
        if (request.Id == Guid.Empty)
        {
            throw new ValidationException($"Invalid MatchFieldId: {request.Id}");
        }

        var existingMatchField = await context.MatchFields
            .FirstOrDefaultAsync(mf => mf.MatchFieldId == request.Id, cancellationToken);

        if (existingMatchField is null)
        {
            throw new NotFoundException($"MatchField {request.Id} not found");
        }

        context.MatchFields.Remove(existingMatchField);
        await context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}

public class DeleteMatchFieldEndpointMapper : IEndpointMapper
{
    public string RoutePrefix => Constants.MatchFieldRoutePrefix;

    public void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.RequireAuthorization();

        // DELETE /api/matchfields/{id}
        groupBuilder.MapDelete("/{id}", async (
            [FromServices] ISender sender,
            Guid id,
            CancellationToken ct) =>
        {
            await sender.Send(new DeleteMatchFieldCommand(id), ct);
            return TypedResults.NoContent();
        })
        .WithName("DeleteMatchField")
        .WithSummary("Delete an existing match field")
        .WithDescription("Deletes a MatchField by ID")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound)
        .WithTags("MatchFields");
    }
}