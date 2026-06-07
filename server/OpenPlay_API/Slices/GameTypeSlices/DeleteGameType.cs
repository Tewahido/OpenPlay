using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OpenPlay_API.Domain.Interfaces;
using OpenPlay_API.Infrastructure.Data;
using OpenPlay_API.Infrastructure.Exceptions.CustomExceptions;
using OpenPlay_API.Slices.Common;

namespace OpenPlay_API.Slices.GameTypeSlices;

public record DeleteGameTypeCommand(int GameTypeId) : IRequest;

public class DeleteGameTypeHandler : IRequestHandler<DeleteGameTypeCommand>
{
    private readonly OpenPlayDbContext _context;

    public DeleteGameTypeHandler(OpenPlayDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(DeleteGameTypeCommand request, CancellationToken cancellationToken)
    {
        if (request.GameTypeId <= 0)
        {
            throw new ValidationException($"Invalid GameTypeId: {request.GameTypeId}");
        }

        var existingGameType = await _context.GameTypes
            .FirstOrDefaultAsync(gt => gt.GameTypeId == request.GameTypeId, cancellationToken);

        if (existingGameType is null)
        {
            throw new NotFoundException($"GameType {request.GameTypeId} not found");
        }

        _context.GameTypes.Remove(existingGameType);
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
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
        });
    }
}