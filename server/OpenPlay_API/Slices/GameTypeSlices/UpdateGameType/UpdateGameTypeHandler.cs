using MediatR;
using OpenPlay_API.Domain.Entities;
using OpenPlay_API.Infrastructure.Data;
using OpenPlay_API.Infrastructure.Exceptions.CustomExceptions;

namespace OpenPlay_API.Slices.GameTypeSlices.UpdateGameType;

public record UpdateGameTypeCommand(int GameTypeId, string Name) : IRequest;

public class UpdateGameTypeHandler : IRequestHandler<UpdateGameTypeCommand>
{
    private readonly OpenPlayDbContext _context;

    public UpdateGameTypeHandler(OpenPlayDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateGameTypeCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ValidationException("GameType Name is required");
        }

        if (request.GameTypeId < 1)
        {
            throw new ValidationException("Invalid GameTypeId");
        }

        var existingGameType = await _context.GameTypes.FindAsync(request.GameTypeId, cancellationToken);

        if (existingGameType is null)
        {
            throw new NotFoundException($"GameType {request.GameTypeId} not found");
        }

        existingGameType.Name = request.Name.Trim();

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}