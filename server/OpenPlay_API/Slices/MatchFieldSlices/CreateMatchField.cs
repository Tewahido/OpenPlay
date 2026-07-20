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

public record CreateMatchFieldCommand(
    [property: SwaggerSchema(Description = "Name of the field", Nullable = false)]
    string Name,

    [property: SwaggerSchema(Description = "Longitude of the field", Nullable = false)]
    float Longitude,

    [property: SwaggerSchema(Description = "Latitude of the field", Nullable = false)]
    float Latitude,

    [property: SwaggerSchema(Description = "Address of the field", Nullable = false)]
    string Address,

    [property: SwaggerSchema(Description = "GameTypeId associated with this field", Nullable = false)]
    int GameTypeId
) : IRequest<MatchField>;

public class CreateMatchFieldHandler(OpenPlayDbContext context)
    : IRequestHandler<CreateMatchFieldCommand, MatchField>
{
    public async Task<MatchField> Handle(CreateMatchFieldCommand request, CancellationToken cancellationToken)
    {
        await CheckIfGameTypeExists(request, cancellationToken);

        var normalizedName = request.Name.Trim();
        var normalizedAddress = request.Address.Trim();

        await CheckForConflictingMatchField(normalizedName, normalizedAddress, cancellationToken);

        var matchField = new MatchField
        {
            Name = normalizedName,
            Longitude = request.Longitude,
            Latitude = request.Latitude,
            Address = normalizedAddress,
            GameTypeId = request.GameTypeId
        };

        context.MatchFields.Add(matchField);

        await context.SaveChangesAsync(cancellationToken);

        return matchField;
    }

    private async Task CheckForConflictingMatchField(string normalizedName, string normalizedAddress, CancellationToken cancellationToken)
    {
        var exists = await context.MatchFields.AnyAsync(mf =>
            mf.Name.ToLower() == normalizedName.ToLower() &&
            mf.Address.ToLower() == normalizedAddress.ToLower(),
            cancellationToken);

        if (exists)
        {
            throw new ConflictException($"MatchField '{normalizedName}' at '{normalizedAddress}' already exists");
        }
    }

    private async Task CheckIfGameTypeExists(CreateMatchFieldCommand request, CancellationToken cancellationToken)
    {
        var gameTypeExists = await context.GameTypes
            .AnyAsync(gt => gt.GameTypeId == request.GameTypeId, cancellationToken);

        if (!gameTypeExists)
        {
            throw new NotFoundException($"GameType with ID {request.GameTypeId} not found");
        }
    }
}

public class CreateMatchFieldValidator : AbstractValidator<CreateMatchFieldCommand>
{
    public CreateMatchFieldValidator()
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

public class CreateMatchFieldEndpointMapper : IEndpointMapper
{
    public string RoutePrefix => Constants.MatchFieldRoutePrefix;

    public void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.RequireAuthorization();

        // POST /api/matchfields
        groupBuilder.MapPost("/", async ([FromServices] ISender sender, [FromBody] CreateMatchFieldCommand command, CancellationToken ct) =>
        {
            var result = await sender.Send(command, ct);

            return TypedResults.Created($"/matchfields/{result.MatchFieldId}", result);
        })
        .WithName("CreateMatchField")
        .WithSummary("Create a new match field")
        .WithDescription("Creates a MatchField with location and GameType association")
        .Produces<MatchField>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound)
        .WithTags("MatchFields");
    }
}