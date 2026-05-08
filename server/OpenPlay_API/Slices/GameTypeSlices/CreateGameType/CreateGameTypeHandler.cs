using MediatR;
using OpenPlay_API.Domain.Entities;
using OpenPlay_API.Infrastructure.Data;

namespace OpenPlay_API.Slices.GameTypeSlices.CreateGameType;

public record CreateGameTypeCommand(string Name) : IRequest<GameType>;

public class CreateGameTypeHandler : IRequestHandler<CreateGameTypeCommand, GameType>
{
    private readonly OpenPlayDbContext _context;

    public CreateGameTypeHandler(OpenPlayDbContext context)
    {
        _context = context;
    }

    public async Task<GameType> Handle(CreateGameTypeCommand request, CancellationToken cancellationToken)
    {
        var gameType = new GameType
        {
            Name = request.Name,
        };

        if (!GameTypeExists(gameType))
        {
            await AddGameTypeToDb(gameType, cancellationToken);
        }

        return gameType;
    }

    private bool GameTypeExists(GameType gameType)
    {
        var exists = _context.GameTypes.Where(gt => string.Equals(gt.Name, gameType.Name, StringComparison.OrdinalIgnoreCase));

        return exists.Any();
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
            Console.WriteLine("Error creating GameType: " + ex.Message);
        }
    }
}
