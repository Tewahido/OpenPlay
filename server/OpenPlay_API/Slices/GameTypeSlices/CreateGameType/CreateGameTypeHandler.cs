using OpenPlay_API.Infrastructure.Data;
using OpenPlay_API.Domain.Entities;
using MediatR;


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

        var exists = _context.GameTypes.Where(gt => string.Equals(gt.Name, gameType.Name, StringComparison.OrdinalIgnoreCase));

        if (!exists.Any())
        {
            _context.GameTypes.Add(gameType);

            await _context.SaveChangesAsync(cancellationToken);
        }

        return;
    }
}
