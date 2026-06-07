using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OpenPlay_API.Domain.Entities;
using OpenPlay_API.Domain.Interfaces;
using OpenPlay_API.Infrastructure.Data;
using OpenPlay_API.Infrastructure.Exceptions.CustomExceptions;
using OpenPlay_API.Slices.Common;

namespace OpenPlay_API.Slices.GameTypeSlices;

public record CreateGameTypeCommand(string Name) : IRequest<GameType>;

public class CreateGameTypeHandler : IRequestHandler<CreateGameTypeCommand, GameType>
{
    private readonly OpenPlayDbContext _context;

    public CreateGameTypeHandler(OpenPlayDbContext context)
    {
        _context = context;
    }

    public async Task<GameType> Handle(CreateGameTypeCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ValidationException("GameType name is required");
        }

        var normalizedName = request.Name.Trim();

        var gameTypeExists = await _context.GameTypes
            .AnyAsync(gt => gt.Name.ToLower() == normalizedName.ToLower(), cancellationToken);

        if (gameTypeExists)
        {
            throw new ConflictException($"GameType '{normalizedName}' already exists");
        }

        var gameType = new GameType
        {
            Name = normalizedName
        };

        _context.GameTypes.Add(gameType);
        await _context.SaveChangesAsync(cancellationToken);

        return gameType;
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
        });
    }
}

