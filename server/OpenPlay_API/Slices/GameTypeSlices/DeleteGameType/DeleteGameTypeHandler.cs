using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenPlay_API.Infrastructure.Data;
using OpenPlay_API.Infrastructure.Exceptions.CustomExceptions;

namespace OpenPlay_API.Slices.GameTypeSlices.DeleteGameType;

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