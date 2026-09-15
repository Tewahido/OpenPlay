using FluentValidation;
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
        var existingMatchField = await GetMatchFieldIfExists(request, cancellationToken);

        // Ensure GameType exists
        await ValidateGameTypeExists(request, cancellationToken);

        MapNewMatchFieldProperties(request, existingMatchField);

        await context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    private void MapNewMatchFieldProperties(UpdateMatchFieldCommand request, MatchField existingMatchField)
    {
        existingMatchField.Name = request.Name.Trim();
        existingMatchField.Longitude = request.Longitude;
        existingMatchField.Latitude = request.Latitude;
        existingMatchField.Address = request.Address.Trim();
        existingMatchField.GameTypeId = request.GameTypeId;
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

public class UpdateMatchFieldValidator : AbstractValidator<UpdateMatchFieldCommand>
{
    public UpdateMatchFieldValidator()
    {
        RuleFor(matchField => matchField.Name)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("Invalid Match Field Name");

        RuleFor(matchField => matchField.Address)
            .NotEmpty()
            .MaximumLength(200)
            .WithMessage("Invalid Match Field Address");

        RuleFor(matchField => matchField.Latitude)
            .InclusiveBetween(-90, 90)
            .WithMessage("Latitude must be between -90 and 90");

        RuleFor(matchField => matchField.Longitude)
            .InclusiveBetween(-180, 180)
            .WithMessage("Longitude must be between -180 and 180");

        RuleFor(matchField => matchField.GameTypeId)
            .GreaterThan(0)
            .WithMessage("Invalid Match Field ID");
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