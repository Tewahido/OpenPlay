using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OpenPlay_API.Domain.Entities;
using OpenPlay_API.Domain.Interfaces;
using OpenPlay_API.Infrastructure.Data;
using OpenPlay_API.Infrastructure.Exceptions.CustomExceptions;
using OpenPlay_API.Slices.Common;
using Swashbuckle.AspNetCore.Annotations;

namespace OpenPlay_API.Slices.MatchFieldSlices;

public record UpdateMatchFieldRequest(
    [property: SwaggerSchema(Description = "Updated name of the MatchField", Nullable = false)]
    string Name,

    [property: SwaggerSchema(Description = "Updated longitude", Nullable = false)]
    float Longitude,

    [property: SwaggerSchema(Description = "Updated latitude", Nullable = false)]
    float Latitude,

    [property: SwaggerSchema(Description = "Updated address", Nullable = false)]
    string Address,

    [property: SwaggerSchema(Description = "Updated GameTypeId", Nullable = false)]
    int GameTypeId
);

public record UpdateMatchFieldCommand(
    [property: SwaggerSchema(Description = "MatchFieldId to update", Nullable = false)]
    Guid Id,

    string Name,
    float Longitude,
    float Latitude,
    string Address,
    int GameTypeId
) : IRequest;

public class UpdateMatchFieldHandler(OpenPlayDbContext context)
    : IRequestHandler<UpdateMatchFieldCommand>
{
    public async Task<Unit> Handle(UpdateMatchFieldCommand request, CancellationToken cancellationToken)
    {
        ValidateRequest(request, cancellationToken);

        var existingMatchField = await GetMatchFieldIfExists(request, cancellationToken);

        // Ensure GameType exists
        await ValidateGameTypeExists(request, cancellationToken);

        existingMatchField.Name = request.Name.Trim();
        existingMatchField.Longitude = request.Longitude;
        existingMatchField.Latitude = request.Latitude;
        existingMatchField.Address = request.Address.Trim();
        existingMatchField.GameTypeId = request.GameTypeId;

        await context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    private void ValidateRequest(UpdateMatchFieldCommand request, CancellationToken cancellationToken)
    {
        if (request.Id == Guid.Empty)
        {
            throw new ValidationException("Invalid MatchFieldId");
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ValidationException("MatchField Name is required");
        }

        if (string.IsNullOrWhiteSpace(request.Address))
        {
            throw new ValidationException("Address is required");
        }
    }

    private async Task<MatchField> GetMatchFieldIfExists(UpdateMatchFieldCommand request, CancellationToken cancellationToken)
    {
        var existingMatchField = await context.MatchFields
            .FirstOrDefaultAsync(mf => mf.MatchFieldId == request.Id, cancellationToken);

        if (existingMatchField is null)
        {
            throw new NotFoundException($"MatchField {request.Id} not found");
        }

        return existingMatchField;
    }

    private async Task ValidateGameTypeExists(UpdateMatchFieldCommand request, CancellationToken cancellationToken)
    {
        var gameTypeExists = await context.GameTypes
            .AnyAsync(gt => gt.GameTypeId == request.GameTypeId, cancellationToken);

        if (!gameTypeExists)
        {
            throw new NotFoundException($"GameType {request.GameTypeId} not found");
        }
    }
}

public class UpdateMatchFieldEndpointMapper : IEndpointMapper
{
    public string RoutePrefix => Constants.MatchFieldRoutePrefix;

    public void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.RequireAuthorization();

        // PUT /api/matchfields/{id}
        groupBuilder.MapPut("/{id}", async ([FromServices] ISender sender, Guid id, [FromBody] UpdateMatchFieldRequest request,CancellationToken ct) =>
        {
            var command = new UpdateMatchFieldCommand(
                id,
                request.Name,
                request.Longitude,
                request.Latitude,
                request.Address,
                request.GameTypeId
            );

            await sender.Send(command, ct);

            return TypedResults.NoContent();
        })
        .WithName("UpdateMatchField")
        .WithSummary("Update an existing match field")
        .WithDescription("Updates MatchField details including location and GameType")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound)
        .WithTags("MatchFields");
    }
}