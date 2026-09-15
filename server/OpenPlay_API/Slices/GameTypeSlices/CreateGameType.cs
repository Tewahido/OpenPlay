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

namespace OpenPlay_API.Slices.GameTypeSlices;

public record CreateGameTypeCommand(
    [property: SwaggerSchema(Description = "Name of the new GameType to be created", Nullable = false)]
    string Name
) : IRequest<GameType>;

public class CreateGameTypeHandler(OpenPlayDbContext context) : IRequestHandler<CreateGameTypeCommand, GameType>
{
    public async Task<GameType> Handle(CreateGameTypeCommand request, CancellationToken cancellationToken)
    {
        var normalizedName = request.Name.Trim();

        await CheckIfGameTypeExistsByName(normalizedName, cancellationToken);

        var gameType = new GameType
        {
            Name = normalizedName
        };

        context.GameTypes.Add(gameType);
        await context.SaveChangesAsync(cancellationToken);

        return gameType;
    }

    private async Task CheckIfGameTypeExistsByName(string gameTypeName, CancellationToken cancellationToken)
    {
        var gameTypeExists = await context.GameTypes.AnyAsync(gt => gt.Name.ToLower() == gameTypeName.ToLower(), cancellationToken);

        if (gameTypeExists)
        {
            throw new ConflictException($"GameType '{gameTypeName}' already exists");
        }
    }
}

public class CreateGameTypeValidator : AbstractValidator<CreateGameTypeCommand>
{
    public CreateGameTypeValidator()
    {
        RuleFor(command => command.Name)
            .NotEmpty()
            .MaximumLength(50)
            .WithMessage("Invalid Game Type Name");
    }
}

public class CreateGameTypeEndpointMapper : IEndpointMapper
{
    public string RoutePrefix => Constants.GameTypeRoutePrefix;

    public void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.RequireAuthorization();

        // POST /api/gametypes
        groupBuilder.MapPost("/", async ([FromServices] ISender sender, [FromBody] CreateGameTypeCommand command, CancellationToken ct) =>
        {
            var result = await sender.Send(command, ct);
            return TypedResults.Created($"/gametypes/{result.GameTypeId}", result);
        })
        .WithName("CreateGameType")
        .WithSummary("Create a new game type")
        .WithDescription("Create a new GameType by providing a Name")
        .Produces(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status409Conflict)
        .WithTags("GameTypes");
    }
}

