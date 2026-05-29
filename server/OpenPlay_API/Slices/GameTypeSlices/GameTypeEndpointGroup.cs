using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using OpenPlay_API.Domain.Entities;
using OpenPlay_API.Slices.GameTypeSlices.CreateGameType;
using OpenPlay_API.Slices.GameTypeSlices.DeleteGameType;
using OpenPlay_API.Slices.GameTypeSlices.UpdateGameType;
using OpenPlay_API.Slices.GameTypeSlices.GetGameTypes;
using OpenPlay_API.Domain.Interfaces;

namespace OpenPlay_API.Slices.GameTypeSlices;

public class GameTypeEndpoints : IEndpointGroup
{
    public string RoutePrefix => "gametypes";
    
    public void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.RequireAuthorization();

        // POST /api/gametypes
        groupBuilder.MapPost("/", async ([FromServices] ISender sender, [FromBody] CreateGameTypeCommand command, CancellationToken ct) =>
        {
            var result = await sender.Send(command, ct);
            return TypedResults.Created($"/gametypes/{result.GameTypeId}", result);
        });

        // DELETE /api/gametypes/{id}
        groupBuilder.MapDelete("/{id}", async ([FromServices] ISender sender, int id, CancellationToken ct) =>
        {
            await sender.Send(new DeleteGameTypeCommand(id), ct);
            return TypedResults.NoContent();
        });

        // PUT /api/gametypes
        groupBuilder.MapPut("/", async ([FromServices] ISender sender, [FromBody] UpdateGameTypeCommand command, CancellationToken ct) =>
        {
            await sender.Send(command, ct);
            return TypedResults.NoContent();
        });

        // GET /api/gametypes
        groupBuilder.MapGet("/", async ([FromServices] ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetGameTypesQuery(), ct);
            return TypedResults.Ok(result);
        });
    }
}