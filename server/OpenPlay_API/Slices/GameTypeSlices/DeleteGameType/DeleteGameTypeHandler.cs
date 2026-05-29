using MediatR;
using OpenPlay_API.Infrastructure.Data;

namespace OpenPlay_API.Slices.GameTypeSlices.DeleteGameType;

public record DeleteGameTypeCommand (int Id) : IRequest;

public class DeleteGameTypeHandler : IRequestHandler<DeleteGameTypeCommand>
{
    private readonly OpenPlayDbContext _context;
    private ILogger<DeleteGameTypeHandler> _logger;

    public DeleteGameTypeHandler(OpenPlayDbContext context, ILogger<DeleteGameTypeHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Unit> Handle(DeleteGameTypeCommand request, CancellationToken cancellationToken)
    {
        if (request.Id <= 0)
        {
            throw new ArgumentException("Invalid GameTypeId");
        }

        try
        {
            var gameType = await _context.GameTypes.FindAsync([request.Id], cancellationToken);

            _context.GameTypes.Remove(gameType);

            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError("Error deleting GameType: " +  ex.Message, ex);
        }


        return Unit.Value;
    }
}
