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
using System.Security.AccessControl;

namespace OpenPlay_API.Slices.GameTypeSlices;

public record DeleteGameTypeCommand(
    [property: SwaggerSchema(Description = "GameTypeId of the GameType to be deleted", Nullable = false)]
    int Id
) : IRequest;

public class DeleteGameTypeHandler(OpenPlayDbContext context) : IRequestHandler<DeleteGameTypeCommand>
{
    public async Task<Unit> Handle(DeleteGameTypeCommand request, CancellationToken cancellationToken)
    {
        var existingGameType = await GetGameTypeIfExists(request, cancellationToken);

        context.GameTypes.Remove(existingGameType);
        await context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    private async Task<GameType> GetGameTypeIfExists(DeleteGameTypeCommand request, CancellationToken cancellationToken)
    {
        var existingGameType = await context.GameTypes
            .FirstOrDefaultAsync(gt => gt.GameTypeId == request.Id, cancellationToken);

        if (existingGameType is null)
        {
            throw new NotFoundException($"GameType {request.Id} not found");
        }

        return existingGameType;
    }
}

public class DeleteGameTypeValidator : AbstractValidator<DeleteGameTypeCommand>
{
    public DeleteGameTypeValidator()
    {
        RuleFor(command => command.Id)
            .GreaterThan(0)
            .WithMessage("Invalid Game Type ID");
    }
}

public class DeletegameTypeEndpointMapper : IEndpointMapper
{
    public string RoutePrefix => Constants.GameTypeRoutePrefix;

    public void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.RequireAuthorization();

        // DELETE /api/gametypes/{id}
        groupBuilder.MapDelete("/{id}", async ([FromServices] ISender sender, int id, CancellationToken ct) =>
        {
            await sender.Send(new DeleteGameTypeCommand(id), ct);
            return TypedResults.NoContent();
        })
        .WithName("DeleteGameType")
        .WithSummary("Delete an existing game type")
        .WithDescription("Deletes an existing game type by ID")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound)
        .WithTags("GameTypes");
    }
}