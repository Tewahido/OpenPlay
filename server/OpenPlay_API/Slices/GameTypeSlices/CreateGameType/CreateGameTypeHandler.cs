using MediatR;
using OpenPlay_API.Domain.Entities;
using OpenPlay_API.Infrastructure.Data;
using System.Threading;


namespace OpenPlay_API.Slices.GameTypeSlices.CreateGameType;

public record CreateGameStypeCommand (string Name) : IRequest;
public class CreateGameTypeHandler : IRequestHandler<CreateGameStypeCommand>
{
    private readonly OpenPlayDbContext _context;

    public CreateGameTypeHandler(OpenPlayDbContext context)
    {
        _context = context;
    }

    public async Task Handle(CreateGameStypeCommand request, CancellationToken cancellationToken)
    {
        var gameType = new GameType
        {
            Name = request.Name,
        };

        if (!GameTypeExists(gameType))
        {
            AddGameTypeToDb(gameType, cancellationToken);
        }

        return;
    }

    private bool GameTypeExists(GameType gameType)
    {
        var exists = _context.GameTypes.Where(gt => string.Equals(gt.Name, gameType.Name, StringComparison.OrdinalIgnoreCase));

        return exists.Any();
    }

    private async void AddGameTypeToDb(GameType gameType, CancellationToken cancellationToken) 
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
