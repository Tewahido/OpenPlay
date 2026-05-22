using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using OpenPlay_API.Domain.Entities;
using OpenPlay_API.Infrastructure.Extensions;
using OpenPlay_API.Slices.GameTypeSlices.CreateGameType;
using OpenPlay_API.Slices.GameTypeSlices.DeleteGameType;
using OpenPlay_API.Slices.GameTypeSlices.UpdateGameType;
using OpenPlay_API.Slices.GameTypeSlices.GetGameTypes;
using OpenPlay_API.Domain.Interfaces;

namespace OpenPlay_API.Slices.GameTypeSlices;

public class GameTypeEndpoints : IEndpointGroup
{
    public static string RoutePrefix => "gametypes";

    public void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.RequireAuthorization();

        groupBuilder.MapPostEndpoint(CreateGameType);
        groupBuilder.MapDeleteEndpoint(DeleteGameType);
        groupBuilder.MapPatchEndpoint(UpdateGameType);
        groupBuilder.MapGetEndpoint(GetGameTypes);
    }

    [EndpointSummary("Create GameType")]
    [EndpointDescription("Create a new GameType.")]
    public static async Task<Created<GameType>> CreateGameType(ISender sender, CreateGameTypeCommand command)
    {
        var gameType = await sender.Send(command);

        return TypedResults.Created($"/{nameof(GameType)}/{gameType.GameTypeId}", gameType);
    }

    [EndpointSummary("Delete GameType")]
    [EndpointDescription("Delete an existing GameType.")]
    public static async Task<NoContent> DeleteGameType(ISender sender, DeleteGameTypeCommand command)
    {
        await sender.Send(command);

        return TypedResults.NoContent();
    }

    [EndpointSummary("Update GameType")]
    [EndpointDescription("Update the Name property of an existing GameType.")]
    public static async Task<Ok> UpdateGameType(ISender sender, UpdateGameTypeCommand command)
    {
        await sender.Send(command);

        return TypedResults.Ok();
    }

    [EndpointSummary("Get GameTypes")]
    [EndpointDescription("Get all existing GameTypes.")]
    public static async Task<Ok> GetGameTypes(ISender sender, GetGameTypesQuery command)
    {
        await sender.Send(command);

        return TypedResults.Ok();
    }
}
