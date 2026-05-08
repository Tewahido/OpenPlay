using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using OpenPlay_API.Domain.Entities;
using OpenPlay_API.Infrastructure.Extensions;
using OpenPlay_API.Slices.Common;
using OpenPlay_API.Slices.GameTypeSlices.CreateGameType;

namespace OpenPlay_API.Slices.GameTypeSlices;

public class GameTypes : IEndpointGroup
{
    public void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.RequireAuthorization();

        groupBuilder.MapPost(CreateGameType);
    }

    [EndpointSummary("Create GameType")]
    [EndpointDescription("Create a new GameType.")]
    public static async Task<Created<GameType>> CreateGameType(ISender sender, CreateGameTypeCommand command)
    {
        var gameType = await sender.Send(command);

        return TypedResults.Created($"/{nameof(GameType)}/{gameType.GameTypeId}", gameType);
    }
}
