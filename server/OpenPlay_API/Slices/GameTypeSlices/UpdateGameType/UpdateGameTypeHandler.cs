using Azure.Core;
using MediatR;
using OpenPlay_API.Domain.Entities;
using OpenPlay_API.Infrastructure.Data;
using System.Threading;

namespace OpenPlay_API.Slices.GameTypeSlices.UpdateGameType;

public record UpdateGameTypeCommand(GameType GameType) : IRequest;

public class UpdateGameTypeHandler : IRequestHandler<UpdateGameTypeCommand>
{
    private readonly OpenPlayDbContext _context;

    public UpdateGameTypeHandler(OpenPlayDbContext context)
    {
        _context = context;
    } 

    public async Task<Unit> Handle(UpdateGameTypeCommand request, CancellationToken cancellationToken)
    {
        if (request.GameType is not null)
        {
            throw new ArgumentNullException("No GameType found in request");
        }

        var existingGameType = await _context.GameTypes.FindAsync([request.GameType!.GameTypeId], cancellationToken);

        if (existingGameType is not null)
        {
            await UpdateGameType(existingGameType ,request.GameType, cancellationToken);
        }

        return Unit.Value;
    }

    private async Task UpdateGameType(GameType existingGameType, GameType gameType, CancellationToken cancellationToken) 
    {
        existingGameType.Name = gameType.Name;

        await _context.SaveChangesAsync();
    }
}
