using MediatR;
using OpenPlay_API.Domain.Entities;
using OpenPlay_API.Infrastructure.Data;

namespace OpenPlay_API.Slices.GameTypeSlices.CreateGameType;

public record CreateGameTypeCommand(string Name) : IRequest<GameType>;

public class CreateGameTypeHandler : IRequestHandler<CreateGameTypeCommand, GameType>
{
    private readonly OpenPlayDbContext _context;
    private ILogger<CreateGameTypeHandler> _logger;

    public CreateGameTypeHandler(OpenPlayDbContext context, ILogger<CreateGameTypeHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<GameType> Handle(CreateGameTypeCommand request, CancellationToken cancellationToken)
    {
        if (request.Name is null)
        {
            throw new ArgumentNullException("No GameType found in request");
        }

        var gameType = new GameType
        {
            Name = request.Name,
        };



        if (!GameTypeExists(gameType))
        {
            await AddGameTypeToDb(gameType, cancellationToken);
        }
        else
        {
            throw new ArgumentException($"GameType \"{gameType.Name}\" already exists");
        }

            return gameType;
    }

    private bool GameTypeExists( GameType gameType)
    {
        var existingGameType = _context.GameTypes.FirstOrDefault(gt => string.Equals(gt.Name, gameType.Name, StringComparison.OrdinalIgnoreCase));

        return existingGameType is not null;
    }

    private async Task AddGameTypeToDb(GameType gameType, CancellationToken cancellationToken) 
    {
        try
        {
            _context.GameTypes.Add(gameType);

            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex) 
        {
            _logger.LogError("Error creating GameType: " + ex.Message, ex);
        }
    }
}
