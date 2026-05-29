using MediatR;
using OpenPlay_API.Domain.Entities;
using OpenPlay_API.Infrastructure.Data;

namespace OpenPlay_API.Slices.GameTypeSlices.UpdateGameType;

public record UpdateGameTypeCommand(GameType GameType) : IRequest;

public class UpdateGameTypeHandler : IRequestHandler<UpdateGameTypeCommand>
{
    private readonly OpenPlayDbContext _context;
    private ILogger<UpdateGameTypeHandler>_logger;

    public UpdateGameTypeHandler(OpenPlayDbContext context, ILogger<UpdateGameTypeHandler> logger)
    {
        _context = context;
        _logger = logger;
    } 

    public async Task<Unit> Handle(UpdateGameTypeCommand request, CancellationToken cancellationToken)
    {
        if (request.GameType is not null)
        {
            throw new ArgumentNullException("No GameType found in request");
        }

        try
        {
            var existingGameType = await _context.GameTypes.FindAsync([request.GameType!.GameTypeId], cancellationToken);

            await UpdateGameType(existingGameType!, request.GameType, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError("Error updating GameType: " +  ex.Message, ex);
        }

        return Unit.Value;
    }

    private async Task UpdateGameType(GameType existingGameType, GameType gameType, CancellationToken cancellationToken) 
    {
        existingGameType.Name = gameType.Name;

        await _context.SaveChangesAsync();
    }
}
