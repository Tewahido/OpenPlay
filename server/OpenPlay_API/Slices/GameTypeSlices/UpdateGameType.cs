using MediatR;
using Microsoft.AspNetCore.Mvc;
using OpenPlay_API.Domain.Entities;
using OpenPlay_API.Domain.Interfaces;
using OpenPlay_API.Infrastructure.Data;
using OpenPlay_API.Infrastructure.Exceptions.CustomExceptions;
using OpenPlay_API.Slices.Common;
using Swashbuckle.AspNetCore.Annotations;
using System.Threading;

namespace OpenPlay_API.Slices.GameTypeSlices;

public record UpdateGameTypeRequest(
    [property: SwaggerSchema(Description = "Updated name of existing GameType", Nullable = false)]
    string Name
);
public record UpdateGameTypeCommand(
    [property: SwaggerSchema(Description = "Updated name of existing GameType", Nullable = false)]
    int Id,

    [property: SwaggerSchema(Description = "GameTypeId of GameType to be updated", Nullable = false)]
    string Name
) : IRequest;

public class UpdateGameTypeHandler(OpenPlayDbContext context) : IRequestHandler<UpdateGameTypeCommand>
{
    public async Task<Unit> Handle(UpdateGameTypeCommand request, CancellationToken cancellationToken)
    {
        ValidateRequest(request);

        var existingGameType = await CheckIfGameTypeExists(request, cancellationToken);

        existingGameType.Name = request.Name.Trim();

        await context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    private void ValidateRequest(UpdateGameTypeCommand request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ValidationException("GameType Name is required");
        }

        if (request.Id < 1)
        {
            throw new ValidationException("Invalid GameTypeId");
        }
    }

    private async Task<GameType> CheckIfGameTypeExists(UpdateGameTypeCommand request, CancellationToken cancellationToken)
    {
        var existingGameType = await context.GameTypes.FindAsync(request.Id, cancellationToken);

        if (existingGameType is null)
        {
            throw new NotFoundException($"GameType {request.Id} not found");
        }

        return existingGameType;
    }
}

public class UpdateGameTypeEndpointMapper : IEndpointMapper
{
    public string RoutePrefix => Constants.GameTypeRoutePrefix;

    public void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.RequireAuthorization();

        // PUT /api/gametypes/{id}
        groupBuilder.MapPut("/{id}", async ([FromServices] ISender sender,int id,  [FromBody] UpdateGameTypeRequest request, CancellationToken ct) =>
        {
            var command = new UpdateGameTypeCommand(id, request.Name);

            await sender.Send(command, ct);
            return TypedResults.NoContent();
        })
        .WithName("UpdateGameType")
        .WithSummary("Update an existing game type")
        .WithDescription("Updates the name of an existing game type by ID")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound)
        .WithTags("GameTypes");
    }
}